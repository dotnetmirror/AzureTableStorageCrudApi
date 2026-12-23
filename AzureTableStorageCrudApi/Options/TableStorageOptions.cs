namespace AzureTableStorageCrudApi.Options
{
    public sealed class TableStorageOptions
    {
        public const string SectionName = "TableStorage";

        public string ConnectionString { get; set; } = string.Empty;
        public string TableName { get; set; } = "Products";
    }
}
