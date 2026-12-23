using AzureTableStorageCrudApi.Models;

namespace AzureTableStorageCrudApi.Services
{
    public interface IProductTableService
    {
        Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct = default);
        Task<ProductResponse?> GetAsync(string category, string id, CancellationToken ct = default);
        Task<IReadOnlyList<ProductResponse>> GetAllAsync(string? category = null, CancellationToken ct = default);
        Task<ProductResponse?> UpdateAsync(string category, string id, UpdateProductRequest request, CancellationToken ct = default);
        Task<bool> DeleteAsync(string category, string id, CancellationToken ct = default);
    }
}
