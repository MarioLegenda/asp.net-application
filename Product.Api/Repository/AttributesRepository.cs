using Microsoft.EntityFrameworkCore;
using Product.Api.Models;

class AttributesRepository
{
    private readonly ProductsDb _productsDb;

    public AttributesRepository(ProductsDb productsDb)
    {
        this._productsDb = productsDb;
    }

    public async Task<List<ProductAttribute>> GetAttributes()
    {
        return await this._productsDb.Attributes.ToListAsync();
    }

    public async Task<ProductAttribute> Create(int id)
    {
        return await this._productsDb.Attributes.FindAsync(id);
    }
}