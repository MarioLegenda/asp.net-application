using ProductModel = Product.Api.Models.Product;
using Product.Api.Models;

class ProductsRepository
{
    private readonly ProductsDb _db;

    public ProductsRepository(ProductsDb db)
    {
        this._db = db;
    }

    public async Task<ProductModel> GetProductAsync(int id)
    {
        return await this._db.Products.FindAsync(id);
    }

    public async Task Create(ProductModel product)
    {
        this._db.Products.Add(product);
        await this._db.SaveChangesAsync();
    }

    public async Task Update(ProductModel existingProduct, ProductModel product)
    {
        existingProduct.Name = product.Name;

        var incomingIds = product.Attributes.Select(a => a.Id).ToHashSet();

        var toRemove = existingProduct.Attributes
        .Where(a => !incomingIds.Contains(a.Id))
        .ToList();

        this._db.Attributes.RemoveRange(toRemove);

        // Add or update attributes
        foreach (var attr in product.Attributes)
        {
            var existingAttr = existingProduct.Attributes
                .FirstOrDefault(a => a.Id == attr.Id);

            if (existingAttr is null)
            {
                // New attribute
                existingProduct.Attributes.Add(new ProductAttribute
                {
                    Name = attr.Name
                });
            }
            else
            {
                // Update existing attribute
                existingAttr.Name = attr.Name;
            }
        }

        await this._db.SaveChangesAsync();
    }
}