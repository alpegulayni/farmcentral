using FarmCentral.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmCentral.Infrastructure.Persistence.Migrations;

[DbContext(typeof(FarmCentralDbContext))]
[Migration("20261215123000_EnforceBatchLivestockOwnership")]
public partial class EnforceBatchLivestockOwnership : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Keep schema changes and statements that reference newly-added columns in separate
        // commands. SQL Server compiles a whole batch before executing it, so a single batch
        // can report "Invalid column name 'BatchId'" even when the column is added earlier in it.
        migrationBuilder.Sql("ALTER TABLE ProductionGroupMembers ADD BatchId uniqueidentifier NULL;");

        migrationBuilder.Sql("""
            UPDATE membership
            SET BatchId = productionGroup.BatchId
            FROM ProductionGroupMembers membership
            INNER JOIN ProductionGroups productionGroup ON productionGroup.Id = membership.ProductionGroupId;
            """);

        migrationBuilder.Sql("""
            -- Preserve legacy group assignments by ensuring each historical/current group member
            -- has a corresponding batch membership before enforcing the composite foreign keys.
            ;WITH LegacyMemberships AS
            (
                SELECT
                    productionGroup.BatchId,
                    groupMember.LivestockId,
                    MIN(groupMember.JoinedOn) AS JoinedOn,
                    CASE
                        WHEN MAX(CASE WHEN groupMember.LeftOn IS NULL THEN 1 ELSE 0 END) = 1 THEN NULL
                        ELSE MAX(groupMember.LeftOn)
                    END AS RemovedOn
                FROM ProductionGroupMembers groupMember
                INNER JOIN ProductionGroups productionGroup ON productionGroup.Id = groupMember.ProductionGroupId
                GROUP BY productionGroup.BatchId, groupMember.LivestockId
            )
            INSERT INTO LivestockBatchMembers
                (Id, BatchId, LivestockId, JoinedOn, RemovedOn, Notes, CreatedAt, UpdatedAt)
            SELECT
                NEWID(), legacy.BatchId, legacy.LivestockId, legacy.JoinedOn, legacy.RemovedOn,
                N'Backfilled from existing production group membership', SYSUTCDATETIME(), NULL
            FROM LegacyMemberships legacy
            WHERE NOT EXISTS
            (
                SELECT 1 FROM LivestockBatchMembers existing
                WHERE existing.BatchId = legacy.BatchId AND existing.LivestockId = legacy.LivestockId
            );
            """);

        migrationBuilder.Sql("""
            IF EXISTS
            (
                SELECT LivestockId
                FROM LivestockBatchMembers
                WHERE RemovedOn IS NULL
                GROUP BY LivestockId
                HAVING COUNT(*) > 1
            )
                THROW 51000, 'Cannot enforce active batch ownership: one or more livestock records belong to multiple active batches. Resolve these memberships before applying this migration.', 1;
            """);

        migrationBuilder.Sql("ALTER TABLE ProductionGroupMembers ALTER COLUMN BatchId uniqueidentifier NOT NULL;");

        migrationBuilder.Sql("""
            DROP INDEX IX_LivestockBatchMembers_BatchId_LivestockId ON LivestockBatchMembers;
            ALTER TABLE LivestockBatchMembers
                ADD CONSTRAINT AK_LivestockBatchMembers_BatchId_LivestockId UNIQUE (BatchId, LivestockId);
            """);

        migrationBuilder.Sql("""
            ALTER TABLE ProductionGroups
                ADD CONSTRAINT AK_ProductionGroups_Id_BatchId UNIQUE (Id, BatchId);
            """);

        migrationBuilder.Sql("""
            CREATE UNIQUE INDEX IX_LivestockBatchMembers_LivestockId_Active
                ON LivestockBatchMembers(LivestockId)
                WHERE RemovedOn IS NULL;

            CREATE INDEX IX_LivestockBatchMembers_BatchId_RemovedOn
                ON LivestockBatchMembers(BatchId, RemovedOn);
            """);

        migrationBuilder.Sql("""
            ALTER TABLE ProductionGroupMembers
                ADD CONSTRAINT FK_ProductionGroupMembers_ProductionGroups_GroupId_BatchId
                FOREIGN KEY (ProductionGroupId, BatchId)
                REFERENCES ProductionGroups(Id, BatchId);
            """);

        migrationBuilder.Sql("""
            ALTER TABLE ProductionGroupMembers
                ADD CONSTRAINT FK_ProductionGroupMembers_LivestockBatchMembers_BatchId_LivestockId
                FOREIGN KEY (BatchId, LivestockId)
                REFERENCES LivestockBatchMembers(BatchId, LivestockId);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            ALTER TABLE ProductionGroupMembers DROP CONSTRAINT FK_ProductionGroupMembers_LivestockBatchMembers_BatchId_LivestockId;
            ALTER TABLE ProductionGroupMembers DROP CONSTRAINT FK_ProductionGroupMembers_ProductionGroups_GroupId_BatchId;
            DROP INDEX IX_LivestockBatchMembers_BatchId_RemovedOn ON LivestockBatchMembers;
            DROP INDEX IX_LivestockBatchMembers_LivestockId_Active ON LivestockBatchMembers;
            ALTER TABLE ProductionGroups DROP CONSTRAINT AK_ProductionGroups_Id_BatchId;
            ALTER TABLE LivestockBatchMembers DROP CONSTRAINT AK_LivestockBatchMembers_BatchId_LivestockId;
            CREATE UNIQUE INDEX IX_LivestockBatchMembers_BatchId_LivestockId
                ON LivestockBatchMembers(BatchId, LivestockId);
            ALTER TABLE ProductionGroupMembers DROP COLUMN BatchId;
            """);
    }
}
