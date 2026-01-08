using Microsoft.EntityFrameworkCore;
using Product.Api.Models;
using ProductModel = Product.Api.Models.Product;

class ProductsDb : DbContext
{
    public ProductsDb(DbContextOptions<ProductsDb> options)
        : base(options) { }

    public DbSet<ProductAttribute> Attributes => Set<ProductAttribute>();
    public DbSet<ProductModel> Products => Set<ProductModel>();
}