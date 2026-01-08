using Microsoft.EntityFrameworkCore;
using Product.Api.Models;
using ProductModel = Product.Api.Models.Product;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ProductsDb>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection")
    ));

builder.Services.AddScoped<AttributesRepository>();
builder.Services.AddScoped<ProductsRepository>();

builder.Services.AddDatabaseDeveloperPageExceptionFilter();

var app = builder.Build();

app.MapGet("/attributes", async (AttributesRepository repository) => {
    return await repository.GetAttributes();
});

app.MapGet("/attribute/{id}", async (int id, AttributesRepository repository) =>
    await repository.Create(id)
        is ProductAttribute attribute
            ? Results.Ok(attribute)
            : Results.NotFound());

app.MapGet("/product/{id}", async (int id, ProductsRepository repository) =>
    await repository.GetProductAsync(id)
        is ProductModel product
            ? Results.Ok(product)
            : Results.NotFound());

app.MapPost("/product", async (ProductModel product, ProductsRepository repository) =>
{
    await repository.Create(product);

    return Results.Created($"/attributes/{product.Id}", product);
});

app.MapPut("/product/{id}", async (int id, ProductsDb db, ProductModel product, ProductsRepository repository) =>
{
    var existingProduct = await db.Products
        .Include(p => p.Attributes)
        .FirstOrDefaultAsync(p => p.Id == id);

    if (existingProduct is null)
        return Results.NotFound();

    await repository.Update(existingProduct, product);

    return Results.Ok(existingProduct);
});

app.MapDelete("/product/{id}", async (int id, ProductsDb db) =>
{
    if (await db.Products.FindAsync(id) is ProductModel product)
    {
        db.Products.Remove(product);
        await db.SaveChangesAsync();
        return Results.NoContent();
    }

    return Results.NotFound();
});

app.Run();

public partial class Program { }
