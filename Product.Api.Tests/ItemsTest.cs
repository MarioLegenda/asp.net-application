namespace Product.Api.Tests;

using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using System.Text.Json;
using Product.Api.Models;

public class ItemsTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ItemsTests()
    {
        _client = new HttpClient
        {
            BaseAddress = new Uri("http://localhost:5252")
        };
    }

    [Fact]
    public async Task Get_Attributes_Response_OK()
    {
        var response = await _client.GetAsync("/attributes");

        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();

        // Deserialize into a single ProductAttribute
        var attributes = JsonSerializer.Deserialize<List<ProductAttribute>>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        attributes.Should().NotBeNull();
    }

    [Fact]
    public async Task Post_Product_Response_OK()
    {
        // Arrange
        var product = new Product
        {
            Name = "Shoe",
        };

        product.Attributes.AddRange(new[]
        {
            new ProductAttribute { Name = "name1" },
            new ProductAttribute { Name = "name2" }
        });

        // Act
        var response = await _client.PostAsJsonAsync("/product", product);

        Console.WriteLine(response.Content);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdProduct = await response.Content.ReadFromJsonAsync<Product>();

        createdProduct.Should().NotBeNull();
        createdProduct!.Id.Should().BeGreaterThan(0);
        createdProduct.Name.Should().Be("Shoe");
    }
    
    [Fact]
    public async Task Get_Product_Response_OK()
    {
        // Arrange
        var product = new Product
        {
            Name = "Shoe",
        };

        product.Attributes.AddRange(new[]
        {
            new ProductAttribute { Name = "name1" },
            new ProductAttribute { Name = "name2" }
        });


        // Act
        var productCreateResponse = await _client.PostAsJsonAsync("/product", product);

        // Assert
        productCreateResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdProduct = await productCreateResponse.Content.ReadFromJsonAsync<Product>();
        createdProduct.Should().NotBeNull();
        createdProduct!.Id.Should().BeGreaterThan(0);
        createdProduct.Name.Should().Be("Shoe");

        var singleProductResponse = await _client.GetAsync($"/product/{createdProduct.Id}");

        singleProductResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var singleProduct = await singleProductResponse.Content.ReadFromJsonAsync<Product>();

        singleProduct.Should().NotBeNull();
        singleProduct!.Id.Should().BeGreaterThan(0);
        singleProduct.Name.Should().Be("Shoe");
    }

    [Fact]
    public async Task Put_Product_Response_OK()
    {
        // Arrange
        var product = new Product
        {
            Name = "Shoe",
        };

        product.Attributes.AddRange(new[]
        {
            new ProductAttribute { Name = "name1" },
            new ProductAttribute { Name = "name2" }
        });


        // Act
        var productCreateResponse = await _client.PostAsJsonAsync("/product", product);

        // Assert
        productCreateResponse.StatusCode.Should().Be(HttpStatusCode.Created);

        var createdProduct = await productCreateResponse.Content.ReadFromJsonAsync<Product>();
        createdProduct.Should().NotBeNull();
        createdProduct!.Id.Should().BeGreaterThan(0);
        createdProduct.Name.Should().Be("Shoe");

        var updatedProduct = new Product
        {
            Name = "Shoe changed",
        };

        updatedProduct.Attributes.AddRange(new[]
        {
            new ProductAttribute { Name = "name1 changed" },
        });

        var singleProductResponse = await _client.PutAsJsonAsync($"/product/{createdProduct.Id}", updatedProduct);

        singleProductResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var singleProduct = await singleProductResponse.Content.ReadFromJsonAsync<Product>();

        singleProduct.Should().NotBeNull();
        singleProduct!.Id.Should().BeGreaterThan(0);
        singleProduct.Name.Should().Be("Shoe changed");
    }
}