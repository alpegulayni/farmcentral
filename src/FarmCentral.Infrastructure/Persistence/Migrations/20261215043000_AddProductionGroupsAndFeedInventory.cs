using FarmCentral.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FarmCentral.Infrastructure.Persistence.Migrations;

[DbContext(typeof(FarmCentralDbContext))]
[Migration("20261215043000_AddProductionGroupsAndFeedInventory")]
public partial class AddProductionGroupsAndFeedInventory : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            CREATE TABLE LivestockBatches (
                Id uniqueidentifier NOT NULL PRIMARY KEY,
                BatchNumber nvarchar(50) NOT NULL,
                Name nvarchar(150) NOT NULL,
                LivestockType nvarchar(30) NOT NULL,
                StartDate date NOT NULL,
                EndDate date NULL,
                Status nvarchar(30) NOT NULL,
                Notes nvarchar(max) NULL,
                CreatedAt datetimeoffset NOT NULL,
                UpdatedAt datetimeoffset NULL
            );
            CREATE UNIQUE INDEX IX_LivestockBatches_BatchNumber ON LivestockBatches(BatchNumber);

            CREATE TABLE ProductionGroups (
                Id uniqueidentifier NOT NULL PRIMARY KEY,
                BatchId uniqueidentifier NOT NULL,
                GroupNumber nvarchar(50) NOT NULL,
                Name nvarchar(150) NOT NULL,
                LivestockType nvarchar(30) NOT NULL,
                Purpose nvarchar(30) NOT NULL,
                Status nvarchar(30) NOT NULL,
                StartDate date NOT NULL,
                EndDate date NULL,
                Notes nvarchar(max) NULL,
                CreatedAt datetimeoffset NOT NULL,
                UpdatedAt datetimeoffset NULL,
                CONSTRAINT FK_ProductionGroups_LivestockBatches_BatchId FOREIGN KEY (BatchId) REFERENCES LivestockBatches(Id)
            );
            CREATE UNIQUE INDEX IX_ProductionGroups_GroupNumber ON ProductionGroups(GroupNumber);
            CREATE INDEX IX_ProductionGroups_BatchId_Status ON ProductionGroups(BatchId, Status);

            CREATE TABLE LivestockBatchMembers (
                Id uniqueidentifier NOT NULL PRIMARY KEY,
                BatchId uniqueidentifier NOT NULL,
                LivestockId uniqueidentifier NOT NULL,
                JoinedOn date NOT NULL,
                RemovedOn date NULL,
                Notes nvarchar(max) NULL,
                CreatedAt datetimeoffset NOT NULL,
                UpdatedAt datetimeoffset NULL,
                CONSTRAINT FK_LivestockBatchMembers_LivestockBatches_BatchId FOREIGN KEY (BatchId) REFERENCES LivestockBatches(Id),
                CONSTRAINT FK_LivestockBatchMembers_Livestock_LivestockId FOREIGN KEY (LivestockId) REFERENCES Livestock(Id)
            );
            CREATE UNIQUE INDEX IX_LivestockBatchMembers_BatchId_LivestockId ON LivestockBatchMembers(BatchId, LivestockId);
            CREATE INDEX IX_LivestockBatchMembers_LivestockId ON LivestockBatchMembers(LivestockId);

            CREATE TABLE ProductionGroupMembers (
                Id uniqueidentifier NOT NULL PRIMARY KEY,
                ProductionGroupId uniqueidentifier NOT NULL,
                LivestockId uniqueidentifier NOT NULL,
                JoinedOn date NOT NULL,
                LeftOn date NULL,
                ExitReason nvarchar(30) NULL,
                Notes nvarchar(max) NULL,
                CreatedAt datetimeoffset NOT NULL,
                UpdatedAt datetimeoffset NULL,
                CONSTRAINT FK_ProductionGroupMembers_ProductionGroups_ProductionGroupId FOREIGN KEY (ProductionGroupId) REFERENCES ProductionGroups(Id),
                CONSTRAINT FK_ProductionGroupMembers_Livestock_LivestockId FOREIGN KEY (LivestockId) REFERENCES Livestock(Id)
            );
            CREATE UNIQUE INDEX IX_ProductionGroupMembers_ProductionGroupId_LivestockId_JoinedOn ON ProductionGroupMembers(ProductionGroupId, LivestockId, JoinedOn);
            CREATE UNIQUE INDEX IX_ProductionGroupMembers_LivestockId ON ProductionGroupMembers(LivestockId) WHERE LeftOn IS NULL;

            CREATE TABLE LivestockProductionStageHistory (
                Id uniqueidentifier NOT NULL PRIMARY KEY,
                LivestockId uniqueidentifier NOT NULL,
                ProductionGroupId uniqueidentifier NOT NULL,
                Stage nvarchar(30) NOT NULL,
                StartedOn date NOT NULL,
                EndedOn date NULL,
                Notes nvarchar(max) NULL,
                CreatedAt datetimeoffset NOT NULL,
                UpdatedAt datetimeoffset NULL,
                CONSTRAINT FK_LivestockProductionStageHistory_Livestock_LivestockId FOREIGN KEY (LivestockId) REFERENCES Livestock(Id),
                CONSTRAINT FK_LivestockProductionStageHistory_ProductionGroups_GroupId FOREIGN KEY (ProductionGroupId) REFERENCES ProductionGroups(Id)
            );
            CREATE INDEX IX_LivestockProductionStageHistory_LivestockId_StartedOn ON LivestockProductionStageHistory(LivestockId, StartedOn);

            CREATE TABLE FeedProducts (
                Id uniqueidentifier NOT NULL PRIMARY KEY,
                Name nvarchar(150) NOT NULL,
                Brand nvarchar(100) NULL,
                Description nvarchar(max) NULL,
                DefaultUnitWeightKg decimal(10,3) NOT NULL,
                IsActive bit NOT NULL,
                CreatedAt datetimeoffset NOT NULL,
                UpdatedAt datetimeoffset NULL
            );
            CREATE INDEX IX_FeedProducts_Name_Brand ON FeedProducts(Name, Brand);

            CREATE TABLE FeedSuppliers (
                Id uniqueidentifier NOT NULL PRIMARY KEY,
                Name nvarchar(150) NOT NULL,
                ContactPerson nvarchar(150) NULL,
                PhoneNumber nvarchar(50) NULL,
                Email nvarchar(150) NULL,
                Address nvarchar(max) NULL,
                IsActive bit NOT NULL,
                Notes nvarchar(max) NULL,
                CreatedAt datetimeoffset NOT NULL,
                UpdatedAt datetimeoffset NULL
            );

            CREATE TABLE FeedSupplierPrices (
                Id uniqueidentifier NOT NULL PRIMARY KEY,
                FeedProductId uniqueidentifier NOT NULL,
                FeedSupplierId uniqueidentifier NOT NULL,
                PricePerUnit decimal(18,2) NOT NULL,
                UnitWeightKg decimal(10,3) NOT NULL,
                EffectiveFrom date NOT NULL,
                EffectiveTo date NULL,
                Notes nvarchar(max) NULL,
                CreatedAt datetimeoffset NOT NULL,
                UpdatedAt datetimeoffset NULL,
                CONSTRAINT FK_FeedSupplierPrices_FeedProducts_FeedProductId FOREIGN KEY (FeedProductId) REFERENCES FeedProducts(Id),
                CONSTRAINT FK_FeedSupplierPrices_FeedSuppliers_FeedSupplierId FOREIGN KEY (FeedSupplierId) REFERENCES FeedSuppliers(Id)
            );
            CREATE INDEX IX_FeedSupplierPrices_FeedProductId_FeedSupplierId_EffectiveFrom ON FeedSupplierPrices(FeedProductId, FeedSupplierId, EffectiveFrom);

            CREATE TABLE FeedPurchases (
                Id uniqueidentifier NOT NULL PRIMARY KEY,
                FeedProductId uniqueidentifier NOT NULL,
                FeedSupplierId uniqueidentifier NOT NULL,
                BatchId uniqueidentifier NULL,
                ProductionGroupId uniqueidentifier NULL,
                ProductionStage nvarchar(30) NULL,
                PurchaseReference nvarchar(80) NOT NULL,
                PurchaseDate date NOT NULL,
                QuantityPurchasedKg decimal(12,3) NOT NULL,
                PackageCount decimal(10,2) NOT NULL,
                UnitWeightKg decimal(10,3) NOT NULL,
                PricePerPackage decimal(18,2) NOT NULL,
                DiscountAmount decimal(18,2) NOT NULL,
                DeliveryCost decimal(18,2) NOT NULL,
                TotalCost decimal(18,2) NOT NULL,
                FirstConsumedOn date NULL,
                LastConsumedOn date NULL,
                DepletedOn date NULL,
                Status nvarchar(30) NOT NULL,
                Notes nvarchar(max) NULL,
                CreatedAt datetimeoffset NOT NULL,
                UpdatedAt datetimeoffset NULL,
                CONSTRAINT FK_FeedPurchases_FeedProducts_FeedProductId FOREIGN KEY (FeedProductId) REFERENCES FeedProducts(Id),
                CONSTRAINT FK_FeedPurchases_FeedSuppliers_FeedSupplierId FOREIGN KEY (FeedSupplierId) REFERENCES FeedSuppliers(Id),
                CONSTRAINT FK_FeedPurchases_LivestockBatches_BatchId FOREIGN KEY (BatchId) REFERENCES LivestockBatches(Id),
                CONSTRAINT FK_FeedPurchases_ProductionGroups_GroupId FOREIGN KEY (ProductionGroupId) REFERENCES ProductionGroups(Id)
            );
            CREATE UNIQUE INDEX IX_FeedPurchases_PurchaseReference ON FeedPurchases(PurchaseReference);
            CREATE INDEX IX_FeedPurchases_FeedProductId_PurchaseDate ON FeedPurchases(FeedProductId, PurchaseDate);
            CREATE INDEX IX_FeedPurchases_ProductionGroupId ON FeedPurchases(ProductionGroupId);

            CREATE TABLE FeedStockTransactions (
                Id uniqueidentifier NOT NULL PRIMARY KEY,
                FeedProductId uniqueidentifier NOT NULL,
                FeedPurchaseId uniqueidentifier NULL,
                ProductionGroupId uniqueidentifier NULL,
                TransactionType nvarchar(30) NOT NULL,
                TransactionDate date NOT NULL,
                QuantityKg decimal(12,3) NOT NULL,
                UnitCost decimal(18,2) NULL,
                Reference nvarchar(max) NULL,
                Reason nvarchar(max) NULL,
                CreatedAt datetimeoffset NOT NULL,
                UpdatedAt datetimeoffset NULL,
                CONSTRAINT FK_FeedStockTransactions_FeedProducts_FeedProductId FOREIGN KEY (FeedProductId) REFERENCES FeedProducts(Id),
                CONSTRAINT FK_FeedStockTransactions_FeedPurchases_PurchaseId FOREIGN KEY (FeedPurchaseId) REFERENCES FeedPurchases(Id),
                CONSTRAINT FK_FeedStockTransactions_ProductionGroups_GroupId FOREIGN KEY (ProductionGroupId) REFERENCES ProductionGroups(Id)
            );
            CREATE INDEX IX_FeedStockTransactions_FeedProductId_TransactionDate ON FeedStockTransactions(FeedProductId, TransactionDate);

            CREATE TABLE FeedConsumptionRecords (
                Id uniqueidentifier NOT NULL PRIMARY KEY,
                FeedProductId uniqueidentifier NOT NULL,
                FeedPurchaseId uniqueidentifier NOT NULL,
                ProductionGroupId uniqueidentifier NOT NULL,
                LivestockId uniqueidentifier NULL,
                StageHistoryId uniqueidentifier NULL,
                ConsumptionDate date NOT NULL,
                QuantityKg decimal(12,3) NOT NULL,
                RecordedBy nvarchar(150) NULL,
                Notes nvarchar(max) NULL,
                CreatedAt datetimeoffset NOT NULL,
                UpdatedAt datetimeoffset NULL,
                CONSTRAINT FK_FeedConsumptionRecords_FeedProducts_ProductId FOREIGN KEY (FeedProductId) REFERENCES FeedProducts(Id),
                CONSTRAINT FK_FeedConsumptionRecords_FeedPurchases_PurchaseId FOREIGN KEY (FeedPurchaseId) REFERENCES FeedPurchases(Id),
                CONSTRAINT FK_FeedConsumptionRecords_ProductionGroups_GroupId FOREIGN KEY (ProductionGroupId) REFERENCES ProductionGroups(Id),
                CONSTRAINT FK_FeedConsumptionRecords_Livestock_LivestockId FOREIGN KEY (LivestockId) REFERENCES Livestock(Id),
                CONSTRAINT FK_FeedConsumptionRecords_StageHistory_StageHistoryId FOREIGN KEY (StageHistoryId) REFERENCES LivestockProductionStageHistory(Id)
            );
            CREATE INDEX IX_FeedConsumptionRecords_ProductionGroupId_ConsumptionDate ON FeedConsumptionRecords(ProductionGroupId, ConsumptionDate);
            CREATE INDEX IX_FeedConsumptionRecords_FeedPurchaseId_ConsumptionDate ON FeedConsumptionRecords(FeedPurchaseId, ConsumptionDate);

            CREATE TABLE ProductionGroupExpenses (
                Id uniqueidentifier NOT NULL PRIMARY KEY,
                ProductionGroupId uniqueidentifier NOT NULL,
                Category nvarchar(30) NOT NULL,
                Description nvarchar(250) NOT NULL,
                Amount decimal(18,2) NOT NULL,
                ExpenseDate date NOT NULL,
                Reference nvarchar(max) NULL,
                Notes nvarchar(max) NULL,
                CreatedAt datetimeoffset NOT NULL,
                UpdatedAt datetimeoffset NULL,
                CONSTRAINT FK_ProductionGroupExpenses_ProductionGroups_GroupId FOREIGN KEY (ProductionGroupId) REFERENCES ProductionGroups(Id)
            );
            CREATE INDEX IX_ProductionGroupExpenses_ProductionGroupId_ExpenseDate ON ProductionGroupExpenses(ProductionGroupId, ExpenseDate);

            CREATE TABLE ProductionGroupValuations (
                Id uniqueidentifier NOT NULL PRIMARY KEY,
                ProductionGroupId uniqueidentifier NOT NULL,
                ValuationDate date NOT NULL,
                AverageWeightKg decimal(10,2) NULL,
                ExpectedPricePerKg decimal(18,2) NULL,
                EstimatedMarketValue decimal(18,2) NOT NULL,
                AccumulatedCost decimal(18,2) NOT NULL,
                ProjectedProfit decimal(18,2) NULL,
                Notes nvarchar(max) NULL,
                CreatedAt datetimeoffset NOT NULL,
                UpdatedAt datetimeoffset NULL,
                CONSTRAINT FK_ProductionGroupValuations_ProductionGroups_GroupId FOREIGN KEY (ProductionGroupId) REFERENCES ProductionGroups(Id)
            );
            CREATE INDEX IX_ProductionGroupValuations_ProductionGroupId_ValuationDate ON ProductionGroupValuations(ProductionGroupId, ValuationDate);
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql("""
            DROP TABLE ProductionGroupValuations;
            DROP TABLE ProductionGroupExpenses;
            DROP TABLE FeedConsumptionRecords;
            DROP TABLE FeedStockTransactions;
            DROP TABLE FeedPurchases;
            DROP TABLE FeedSupplierPrices;
            DROP TABLE FeedSuppliers;
            DROP TABLE FeedProducts;
            DROP TABLE LivestockProductionStageHistory;
            DROP TABLE ProductionGroupMembers;
            DROP TABLE LivestockBatchMembers;
            DROP TABLE ProductionGroups;
            DROP TABLE LivestockBatches;
            """);
    }
}
