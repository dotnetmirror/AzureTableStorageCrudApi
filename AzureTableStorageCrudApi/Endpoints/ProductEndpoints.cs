
using AzureTableStorageCrudApi.Models;
using AzureTableStorageCrudApi.Services;
using Microsoft.AspNetCore.Http.HttpResults;

namespace AzureTableStorageCrudApi.Endpoints;

public static class ProductEndpoints
{
    public static RouteGroupBuilder MapProductEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/products")
            .WithTags("Products");

        group.MapGet("/", GetAllProducts);
        group.MapGet("/{category}/{id}", GetProductById).WithName(nameof(GetProductById));
        group.MapPost("/", CreateProduct);
        group.MapPut("/{category}/{id}", UpdateProduct);
        group.MapDelete("/{category}/{id}", DeleteProduct);

        return group;
    }

    private static async Task<Ok<IReadOnlyList<ProductResponse>>> GetAllProducts(
        string? category,
        IProductTableService productService,
        CancellationToken ct)
    {
        var products = await productService.GetAllAsync(category, ct);
        return TypedResults.Ok(products);
    }

    private static async Task<Results<Ok<ProductResponse>, NotFound>> GetProductById(
        string category,
        string id,
        IProductTableService productService,
        CancellationToken ct)
    {
        var product = await productService.GetAsync(category, id, ct);
        return product is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(product);
    }

    private static async Task<CreatedAtRoute<ProductResponse>> CreateProduct(
        CreateProductRequest request,
        IProductTableService productService,
        CancellationToken ct)
    {
        var created = await productService.CreateAsync(request, ct);
        return TypedResults.CreatedAtRoute(
            created,
            nameof(GetProductById),
            new { category = created.Category, id = created.Id });
    }

    private static async Task<Results<Ok<ProductResponse>, NotFound>> UpdateProduct(
        string category,
        string id,
        UpdateProductRequest request,
        IProductTableService productService,
        CancellationToken ct)
    {
        var updated = await productService.UpdateAsync(category, id, request, ct);
        return updated is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(updated);
    }

    private static async Task<Results<NoContent, NotFound>> DeleteProduct(
        string category,
        string id,
        IProductTableService productService,
        CancellationToken ct)
    {
        var deleted = await productService.DeleteAsync(category, id, ct);
        return deleted
            ? TypedResults.NoContent()
            : TypedResults.NotFound();
    }
}