using Azure;
using Azure.Data.Tables;
using AzureTableStorageCrudApi.Models;
using AzureTableStorageCrudApi.Options;
using Microsoft.Extensions.Options;

namespace AzureTableStorageCrudApi.Services
{
    public  class ProductTableService : IProductTableService
    {
        private readonly TableClient _tableClient;

        public ProductTableService(
            TableServiceClient tableServiceClient,
            IOptions<TableStorageOptions> options)
        {
            _tableClient = tableServiceClient.GetTableClient(options.Value.TableName);
        }

        public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken ct = default)
        {
            await _tableClient.CreateIfNotExistsAsync(ct);
            var entity = new ProductEntity
            {
                PartitionKey = request.Category.Trim(),
                RowKey = Guid.NewGuid().ToString("N"),
                Name = request.Name.Trim(),
                Price = request.Price,
                StockQuantity = request.StockQuantity
            };

            await _tableClient.AddEntityAsync(entity, ct);

            return MapToResponse(entity);
        }

        public async Task<ProductResponse?> GetAsync(string category, string id, CancellationToken ct = default)
        {
            var response = await _tableClient.GetEntityIfExistsAsync<ProductEntity>(category, id, cancellationToken: ct);
            return response.HasValue ? MapToResponse(response.Value!) : null;
        }

        public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(string? category = null, CancellationToken ct = default)
        {
            await _tableClient.CreateIfNotExistsAsync(ct);

            var results = new List<ProductResponse>();

            AsyncPageable<ProductEntity> query = string.IsNullOrWhiteSpace(category)
                ? _tableClient.QueryAsync<ProductEntity>(cancellationToken: ct)
                : _tableClient.QueryAsync<ProductEntity>(e => e.PartitionKey == category, cancellationToken: ct);

            await foreach (var entity in query.WithCancellation(ct))
            {
                results.Add(MapToResponse(entity));
            }

            return results;
        }

        public async Task<ProductResponse?> UpdateAsync(
            string category,
            string id,
            UpdateProductRequest request,
            CancellationToken ct = default)
        {
            var existing = await _tableClient.GetEntityIfExistsAsync<ProductEntity>(category, id, cancellationToken: ct);
            if (!existing.HasValue)
            {
                return null;
            }

            var entity = existing.Value!;
            entity.Name = request.Name.Trim();
            entity.Price = request.Price;
            entity.StockQuantity = request.StockQuantity;

            // Uses existing ETag for optimistic concurrency
            await _tableClient.UpdateEntityAsync(entity, entity.ETag, TableUpdateMode.Replace, ct);

            return MapToResponse(entity);
        }

        public async Task<bool> DeleteAsync(string category, string id, CancellationToken ct = default)
        {
            var existing = await _tableClient.GetEntityIfExistsAsync<ProductEntity>(category, id, cancellationToken: ct);
            if (!existing.HasValue)
            {
                return false;
            }

            await _tableClient.DeleteEntityAsync(category, id, existing.Value!.ETag, ct);
            return true;
        }

        private static ProductResponse MapToResponse(ProductEntity entity) =>
            new(
                entity.PartitionKey,
                entity.RowKey,
                entity.Name,
                entity.Price,
                entity.StockQuantity,
                entity.Timestamp);
    }
}