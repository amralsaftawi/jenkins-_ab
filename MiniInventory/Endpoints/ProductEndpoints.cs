using MiniInventory.Models;
using MiniInventory.Services;

namespace MiniInventory.Endpoints;

public static class ProductEndpoints
{
    public static IEndpointRouteBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products");

        group.MapGet("/", (ProductService service) =>
        {
            return Results.Ok(service.GetAll());
        });

        group.MapGet("/{id:int}", (int id, ProductService service) =>
        {
            var product = service.GetById(id);
            return product is null ? Results.NotFound() : Results.Ok(product);
        });

        group.MapPost("/", (CreateProductRequest request, ProductService service) =>
        {
            var (isValid, product) = service.Create(request);
            if (!isValid || product is null)
            {
                return Results.BadRequest();
            }

            return Results.Created($"/api/products/{product.Id}", product);
        });

        group.MapDelete("/{id:int}", (int id, ProductService service) =>
        {
            var deleted = service.Delete(id);
            return deleted ? Results.NoContent() : Results.NotFound();
        });

        return app;
    }
}
