using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using FarmCentral.Infrastructure.Persistence;

namespace FarmCentral.Api.Controllers;

[ApiController]
[Route("api/v1/admin/data-management")]
public sealed class DataManagementController(
    FarmCentralDbContext db,
    IConfiguration configuration) : ControllerBase
{
    [HttpGet("tables")]
    public async Task<IActionResult> GetTables(CancellationToken cancellationToken)
    {
        var tables = GetMappedEntities();
        var result = new List<DataTableInfo>();
        foreach (var entity in tables)
        {
            var table = GetTable(entity);
            var count = await CountAsync(table, cancellationToken);
            result.Add(new DataTableInfo(
                GetKey(entity), entity.ClrType.Name, table.Name, count,
                entity.GetForeignKeys()
                    .Select(fk => GetKey(fk.PrincipalEntityType))
                    .Distinct()
                    .ToArray()));
        }

        return Ok(result.OrderBy(x => x.DisplayName));
    }

    [HttpPost("preview")]
    public async Task<IActionResult> Preview(
        DataClearRequest request,
        CancellationToken cancellationToken)
    {
        if (!TryResolveSelection(request, out var selected, out var error))
            return BadRequest(new { message = error });

        var plan = BuildPlan(selected);
        var counts = await GetCountsAsync(plan, cancellationToken);
        return Ok(new DataClearPreview(
            request.Tables.Distinct(StringComparer.OrdinalIgnoreCase).ToArray(),
            plan.Select(x => GetKey(x)).ToArray(),
            counts,
            counts.Sum(x => x.RecordCount)));
    }

    [HttpPost("clear")]
    public async Task<IActionResult> Clear(
        DataClearRequest request,
        CancellationToken cancellationToken)
    {
        if (!configuration.GetValue<bool>("AdminDataManagement:EnableDelete"))
            return StatusCode(StatusCodes.Status503ServiceUnavailable,
                new { message = "Data clearing is disabled. Set AdminDataManagement:EnableDelete=true only in a controlled environment." });

        if (!TryResolveSelection(request, out var selected, out var error))
            return BadRequest(new { message = error });

        var plan = BuildPlan(selected);
        var counts = await GetCountsAsync(plan, cancellationToken);
        if (counts.Sum(x => x.RecordCount) == 0)
            return Ok(new DataClearResult(counts, 0));

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            // Nullable self-references (e.g. livestock parent links) must be cleared
            // before deleting every row from the same table under RESTRICT constraints.
            foreach (var entity in plan.Where(HasNullableSelfReference))
                await NullSelfReferencesAsync(entity, cancellationToken);

            foreach (var entity in plan)
            {
                var table = GetTable(entity);
                // Identifiers come only from EF model metadata and are SQL-quoted;
                // SQL parameters cannot be used for table or column identifiers.
#pragma warning disable EF1002
                await db.Database.ExecuteSqlRawAsync(
                    $"DELETE FROM {Quote(table.Schema ?? "dbo")}.{Quote(table.Name)}",
                    cancellationToken);
#pragma warning restore EF1002
            }

            await transaction.CommitAsync(cancellationToken);
            return Ok(new DataClearResult(counts, counts.Sum(x => x.RecordCount)));
        }
        catch
        {
            await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private IReadOnlyList<IEntityType> GetMappedEntities() =>
        db.Model.GetEntityTypes()
            .Where(x => x.GetTableName() is not null && !x.IsOwned() && !x.HasSharedClrType)
            .DistinctBy(x => (x.GetSchema(), x.GetTableName()))
            .ToArray();

    private bool TryResolveSelection(
        DataClearRequest request,
        out List<IEntityType> selected,
        out string? error)
    {
        selected = [];
        error = null;
        if (request.Tables is null || request.Tables.Count == 0)
        {
            error = "Select at least one data table.";
            return false;
        }

        var available = GetMappedEntities();
        foreach (var key in request.Tables.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            var entity = available.FirstOrDefault(x =>
                string.Equals(GetKey(x), key, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(x.ClrType.Name, key, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(x.GetTableName(), key, StringComparison.OrdinalIgnoreCase));
            if (entity is null)
            {
                error = $"Unknown or unsupported data table: {key}.";
                return false;
            }
            if (!selected.Contains(entity))
                selected.Add(entity);
        }

        return true;
    }

    private List<IEntityType> BuildPlan(IEnumerable<IEntityType> selected)
    {
        var all = GetMappedEntities();
        var included = new HashSet<IEntityType>(selected);
        var pending = new Queue<IEntityType>(included);

        // Selecting a parent table includes every dependent table recursively.
        while (pending.TryDequeue(out var parent))
        {
            foreach (var dependent in all.Where(x =>
                         x.GetForeignKeys().Any(fk => fk.PrincipalEntityType == parent)))
            {
                if (included.Add(dependent))
                    pending.Enqueue(dependent);
            }
        }

        // Produce child-first order so RESTRICT foreign keys are respected.
        var ordered = new List<IEntityType>();
        var visiting = new HashSet<IEntityType>();
        var visited = new HashSet<IEntityType>();

        void Visit(IEntityType entity)
        {
            if (visited.Contains(entity))
                return;
            if (!visiting.Add(entity))
                throw new InvalidOperationException(
                    $"A circular non-self table dependency was found for {GetKey(entity)}. No data was deleted.");

            foreach (var child in included.Where(x =>
                         x != entity && x.GetForeignKeys()
                             .Any(fk => fk.PrincipalEntityType == entity)))
                Visit(child);

            visiting.Remove(entity);
            visited.Add(entity);
            ordered.Add(entity);
        }

        foreach (var entity in included)
            Visit(entity);

        return ordered;
    }

    private async Task<List<DataTableCount>> GetCountsAsync(
        IEnumerable<IEntityType> entities,
        CancellationToken cancellationToken)
    {
        var result = new List<DataTableCount>();
        foreach (var entity in entities)
        {
            var table = GetTable(entity);
            result.Add(new DataTableCount(GetKey(entity), table.Name,
                await CountAsync(table, cancellationToken)));
        }
        return result;
    }

    private Task<long> CountAsync(StoreObjectIdentifier table, CancellationToken cancellationToken)
    {
        var sql = $"SELECT COUNT_BIG(*) AS [Value] FROM {Quote(table.Schema ?? "dbo")}.{Quote(table.Name)}";
        return db.Database.SqlQueryRaw<long>(sql).SingleAsync(cancellationToken);
    }

    private async Task NullSelfReferencesAsync(IEntityType entity, CancellationToken cancellationToken)
    {
        var table = GetTable(entity);
        var nullableColumns = entity.GetForeignKeys()
            .Where(fk => fk.PrincipalEntityType == entity)
            .SelectMany(fk => fk.Properties)
            .Where(property => property.IsNullable)
            .Select(property => property.GetColumnName(table))
            .Where(name => name is not null)
            .Distinct()
            .ToArray();

        if (nullableColumns.Length == 0)
            return;

        var assignments = string.Join(", ", nullableColumns.Select(column =>
            $"{Quote(column!)} = NULL"));
        // Column and table identifiers come from EF model metadata and are quoted.
        // SQL parameters cannot be used for identifiers.
#pragma warning disable EF1002
        await db.Database.ExecuteSqlRawAsync(
            $"UPDATE {Quote(table.Schema ?? "dbo")}.{Quote(table.Name)} SET {assignments}",
            cancellationToken);
#pragma warning restore EF1002
    }

    private static bool HasNullableSelfReference(IEntityType entity) =>
        entity.GetForeignKeys().Any(fk =>
            fk.PrincipalEntityType == entity && fk.Properties.Any(property => property.IsNullable));

    private static StoreObjectIdentifier GetTable(IEntityType entity) =>
        StoreObjectIdentifier.Table(entity.GetTableName()!, entity.GetSchema());

    private static string GetKey(IEntityType entity) =>
        entity.GetTableName() ?? entity.ClrType.Name;

    private static string Quote(string identifier) =>
        $"[{identifier.Replace("]", "]]", StringComparison.Ordinal)}]";
}

public sealed record DataClearRequest(IReadOnlyList<string> Tables);
public sealed record DataTableInfo(
    string Key, string DisplayName, string TableName, long RecordCount,
    IReadOnlyList<string> DependsOn);
public sealed record DataTableCount(string Key, string TableName, long RecordCount);
public sealed record DataClearPreview(
    IReadOnlyList<string> SelectedTables,
    IReadOnlyList<string> TablesToClear,
    IReadOnlyList<DataTableCount> Counts,
    long TotalRecords);
public sealed record DataClearResult(IReadOnlyList<DataTableCount> DeletedTables, long TotalDeleted);
