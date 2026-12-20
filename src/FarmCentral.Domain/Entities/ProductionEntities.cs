namespace FarmCentral.Domain.Entities;

public enum LivestockBatchStatus { Active = 1, Completed = 2, Archived = 3 }
public enum ProductionGroupStatus { Active = 1, Paused = 2, Completed = 3, Archived = 4 }
public enum ProductionPurpose { Growing = 1, Fattening = 2, Breeding = 3, Gestating = 4, Farrowing = 5, Lactating = 6, Weaning = 7, Finishing = 8, Other = 99 }
public enum ProductionStage { Starter = 1, Grower = 2, Finisher = 3, Breeder = 4, Gestation = 5, Lactation = 6, Weaning = 7, Maintenance = 8, Other = 99 }
public enum GroupMemberExitReason { Transferred = 1, Sold = 2, Deceased = 3, Removed = 4 }
public enum FeedStockTransactionType { Purchase = 1, Consumption = 2, AdjustmentIn = 3, AdjustmentOut = 4, Damaged = 5, Expired = 6, Returned = 7, TransferIn = 8, TransferOut = 9 }
public enum FeedPurchaseStatus { Open = 1, Depleted = 2, Closed = 3 }
public enum ProductionExpenseCategory { Feed = 1, AnimalPurchase = 2, Medicine = 3, Veterinary = 4, Labor = 5, Utilities = 6, Transport = 7, Other = 99 }

public sealed class LivestockBatch : Entity
{
    public string BatchNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public LivestockType LivestockType { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public LivestockBatchStatus Status { get; set; } = LivestockBatchStatus.Active;
    public string? Notes { get; set; }
}

public sealed class ProductionGroup : Entity
{
    public decimal? TargetProfitMargin { get; set; } = 50m;
    public bool IncludeGeneralLivestockExpenses { get; set; }
    public bool IncludeProductionFeedCosts { get; set; } = true;
    public Guid BatchId { get; set; }
    public string GroupNumber { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public LivestockType LivestockType { get; set; }
    public ProductionPurpose Purpose { get; set; }
    public ProductionGroupStatus Status { get; set; } = ProductionGroupStatus.Active;
    public DateOnly StartDate { get; set; }
    public DateOnly? EndDate { get; set; }
    public string? Notes { get; set; }
}

public sealed class LivestockBatchMember : Entity
{
    public Guid BatchId { get; set; }
    public Guid LivestockId { get; set; }
    public DateOnly JoinedOn { get; set; }
    public DateOnly? RemovedOn { get; set; }
    public string? Notes { get; set; }
}

public sealed class ProductionGroupMember : Entity
{
    public Guid ProductionGroupId { get; set; }
    public Guid BatchId { get; set; }
    public Guid LivestockId { get; set; }
    public DateOnly JoinedOn { get; set; }
    public DateOnly? LeftOn { get; set; }
    public GroupMemberExitReason? ExitReason { get; set; }
    public string? Notes { get; set; }
}

public sealed class LivestockProductionStageHistory : Entity
{
    public Guid LivestockId { get; set; }
    public Guid ProductionGroupId { get; set; }
    public ProductionStage Stage { get; set; }
    public DateOnly StartedOn { get; set; }
    public DateOnly? EndedOn { get; set; }
    public string? Notes { get; set; }
}

public sealed class FeedProduct : Entity
{
    public string Name { get; set; } = string.Empty;
    public string? Brand { get; set; }
    public string? Description { get; set; }
    public decimal DefaultUnitWeightKg { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class FeedSupplier : Entity
{
    public string Name { get; set; } = string.Empty;
    public string? ContactPerson { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Email { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    public string? Notes { get; set; }
}

public sealed class FeedSupplierPrice : Entity
{
    public Guid FeedProductId { get; set; }
    public Guid FeedSupplierId { get; set; }
    public decimal PricePerUnit { get; set; }
    public decimal UnitWeightKg { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public string? Notes { get; set; }
}

public sealed class FeedPurchase : Entity
{
    public Guid FeedProductId { get; set; }
    public Guid FeedSupplierId { get; set; }
    public Guid? BatchId { get; set; }
    public Guid? ProductionGroupId { get; set; }
    public ProductionStage? ProductionStage { get; set; }
    public string PurchaseReference { get; set; } = string.Empty;
    public DateOnly PurchaseDate { get; set; }
    public decimal QuantityPurchasedKg { get; set; }
    public decimal PackageCount { get; set; }
    public decimal UnitWeightKg { get; set; }
    public decimal PricePerPackage { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal DeliveryCost { get; set; }
    public decimal TotalCost { get; set; }
    public DateOnly? FirstConsumedOn { get; set; }
    public DateOnly? LastConsumedOn { get; set; }
    public DateOnly? DepletedOn { get; set; }
    public FeedPurchaseStatus Status { get; set; } = FeedPurchaseStatus.Open;
    public string? Notes { get; set; }
}

public sealed class FeedStockTransaction : Entity
{
    public Guid FeedProductId { get; set; }
    public Guid? FeedPurchaseId { get; set; }
    public Guid? ProductionGroupId { get; set; }
    public FeedStockTransactionType TransactionType { get; set; }
    public DateOnly TransactionDate { get; set; }
    public decimal QuantityKg { get; set; }
    public decimal? UnitCost { get; set; }
    public string? Reference { get; set; }
    public string? Reason { get; set; }
}

public sealed class FeedConsumptionRecord : Entity
{
    public Guid FeedProductId { get; set; }
    public Guid FeedPurchaseId { get; set; }
    public Guid ProductionGroupId { get; set; }
    public Guid? LivestockId { get; set; }
    public Guid? StageHistoryId { get; set; }
    public DateOnly ConsumptionDate { get; set; }
    public decimal QuantityKg { get; set; }
    public string? RecordedBy { get; set; }
    public string? Notes { get; set; }
}

public sealed class ProductionGroupExpense : Entity
{
    public Guid ProductionGroupId { get; set; }
    public ProductionExpenseCategory Category { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateOnly ExpenseDate { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
}

public sealed class ProductionGroupValuation : Entity
{
    public Guid ProductionGroupId { get; set; }
    public DateOnly ValuationDate { get; set; }
    public decimal? AverageWeightKg { get; set; }
    public decimal? ExpectedPricePerKg { get; set; }
    public decimal EstimatedMarketValue { get; set; }
    public decimal AccumulatedCost { get; set; }
    public decimal? ProjectedProfit { get; set; }
    public string? Notes { get; set; }
}
