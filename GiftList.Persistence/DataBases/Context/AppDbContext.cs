using GiftList.Domain.Entities.ContextDb.AICatalog;
using GiftList.Domain.Entities.ContextDb.Friendships;
using GiftList.Domain.Entities.ContextDb.Notifications;
using GiftList.Domain.Entities.ContextDb.StoredFiles;

namespace GiftList.Persistence.DataBases.Context;
public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    // Identity
    public DbSet<User> Users => Set<User>();
    public DbSet<Guest> Guests => Set<Guest>();
    public DbSet<StaffUser> StaffUsers => Set<StaffUser>();
    public DbSet<Vendor> Vendors => Set<Vendor>();

    // Lists
    public DbSet<GiftListEntity> GiftLists => Set<GiftListEntity>();
    public DbSet<GiftItem> GiftItems => Set<GiftItem>();
    public DbSet<Group> Groups => Set<Group>();
    public DbSet<GroupMember> GroupMembers => Set<GroupMember>();
    public DbSet<Reservation> Reservations => Set<Reservation>();

    // Catalog
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<ProductCategory> ProductCategories => Set<ProductCategory>();
    public DbSet<PromoCode> PromoCodes => Set<PromoCode>();

    // Logs
    public DbSet<ActivityLog> ActivityLogs => Set<ActivityLog>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    
    //friends
    public DbSet<Friendship> Friendships => Set<Friendship>();
    
    //notifications
    public DbSet<Notification> Notifications => Set<Notification>();
    
    //storage
    public DbSet<StoredFile> StoredFiles => Set<StoredFile>();
    
    //Ai Catalog
    public DbSet<ScrapedStore> ScrapedStores => Set<ScrapedStore>();
    public DbSet<ScrapedProduct> ScrapedProducts => Set<ScrapedProduct>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(
            Assembly.GetExecutingAssembly(),
            t => t.Namespace?.StartsWith("GiftList.Persistence.DataBases") == true);
    }
}