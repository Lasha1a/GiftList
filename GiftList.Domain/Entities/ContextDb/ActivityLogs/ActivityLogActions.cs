namespace GiftList.Domain.Entities.ContextDb.ActivityLogs;

public static class ActivityLogActions
{
    public const string Reserved = "reserved";
    public const string Purchased = "purchased";
    public const string ReservationCancelled = "reservation_cancelled";
    public const string GuestMerged = "guest_merged";
    public const string DuplicateResolved = "duplicate_resolved";
    public const string ListCreated = "list_created";
    public const string GroupJoined = "group_joined";
}