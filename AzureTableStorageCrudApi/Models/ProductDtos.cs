using System.ComponentModel.DataAnnotations;

namespace AzureTableStorageCrudApi.Models
{
        public sealed record CreateProductRequest(
        [Required] string Category,
        [Required] string Name,
        [Range(0.01, double.MaxValue)] double Price,
        [Range(0, int.MaxValue)] int StockQuantity);

    public sealed record UpdateProductRequest(
        [Required] string Name,
        [Range(0.01, double.MaxValue)] double Price,
        [Range(0, int.MaxValue)] int StockQuantity);

    public sealed record ProductResponse(
        string Category,
        string Id,
        string Name,
        double Price,
        int StockQuantity,
        DateTimeOffset? LastUpdated);


}
