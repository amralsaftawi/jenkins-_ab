using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace MiniInventory.Tests;

public class ProductsApiTests
{
    [Fact]
    public async Task GetAllProducts_ReturnsProducts()
    {
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/products");

        response.EnsureSuccessStatusCode();

        var products = await response.Content
            .ReadFromJsonAsync<List<ProductResponse>>();

        Assert.NotNull(products);
        Assert.NotEmpty(products);
        Assert.Contains(products, p => p.Name == "Keyboard");
        Assert.Contains(products, p => p.Name == "Mouse");
        Assert.Contains(products, p => p.Name == "Monitor");
    }

    [Fact]
    public async Task GetProduct_WithExistingId_ReturnsProduct()
    {
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/products/1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var product = await response.Content
            .ReadFromJsonAsync<ProductResponse>();

        Assert.NotNull(product);
        Assert.Equal(1, product.Id);
        Assert.Equal("Keyboard", product.Name);
    }

    [Fact]
    public async Task GetProduct_WithNonExistingId_ReturnsNotFound()
    {
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var response = await client.GetAsync("/api/products/999");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_WithValidData_ReturnsCreated()
    {
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var request = new
        {
            Name = "Headset",
            Price = 1200
        };

        var response = await client.PostAsJsonAsync(
            "/api/products",
            request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var product = await response.Content
            .ReadFromJsonAsync<ProductResponse>();

        Assert.NotNull(product);
        Assert.Equal("Headset", product.Name);
        Assert.Equal(1200, product.Price);
    }

    [Fact]
    public async Task CreateProduct_WithInvalidData_ReturnsBadRequest()
    {
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var request = new
        {
            Name = "",
            Price = -10
        };

        var response = await client.PostAsJsonAsync(
            "/api/products",
            request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task DeleteProduct_WithExistingId_ReturnsNoContent()
    {
        using var factory = new WebApplicationFactory<Program>();
        var client = factory.CreateClient();

        var response = await client.DeleteAsync("/api/products/1");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await client.GetAsync("/api/products/1");

        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }
}

public record ProductResponse(int Id, string Name, decimal Price);
