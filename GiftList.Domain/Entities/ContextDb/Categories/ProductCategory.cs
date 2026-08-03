using GiftList.Domain.Common.Entities;

namespace GiftList.Domain.Entities.ContextDb.Categories;

public class ProductCategory : AuditableEntity
{
    public Guid ProductId { get; private set; }
    public Guid CategoryId { get; private set; }

    public ProductCategory() { }

    public ProductCategory(Guid productId, Guid categoryId)
    {
        ProductId = productId;
        CategoryId = categoryId;
    }
}