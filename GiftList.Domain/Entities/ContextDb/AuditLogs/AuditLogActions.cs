namespace GiftList.Domain.Entities.ContextDb.AuditLogs;

public static class AuditLogActions
{
    public const string StoreAdded = "store_added";
    public const string StoreRemoved = "store_removed";
    public const string StoreFeatured = "store_featured";
    public const string CommissionSet = "commission_set";
    public const string UserSuspended = "user_suspended";
    public const string UserReactivated = "user_reactivated";
    public const string DuplicateResolved = "duplicate_resolved";
    public const string GuestMerged = "guest_merged";
}