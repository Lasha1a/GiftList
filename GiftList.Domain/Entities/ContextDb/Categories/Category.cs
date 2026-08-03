using GiftList.Domain.Common.Entities;

namespace GiftList.Domain.Entities.ContextDb.Categories;

public class Category : AuditableEntity
{
    public string Name { get; private set; } = string.Empty;
    public string? Slug { get; private set; }
    public bool IsActive { get; private set; } = true;

    public Category() { }

    public Category(string name, string? slug)
    {
        Name = name;
        Slug = slug;
    }

    public void Update(string? name, string? slug, string modifiedBy, string? ipAddress)
    {
        Name = name ?? Name;
        Slug = slug ?? Slug;
        SetModificationTracking(modifiedBy, ipAddress);
    }

    public void SetActive(bool isActive, string modifiedBy, string? ipAddress)
    {
        IsActive = isActive;
        SetModificationTracking(modifiedBy, ipAddress);
    }
}