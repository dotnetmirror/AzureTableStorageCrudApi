using AzureTableStorageCrudApi.Services;
using AzureTableStorageCrudApi.Options;
using Azure.Data.Tables;
using Microsoft.Extensions.Options;
using AzureTableStorageCrudApi.Endpoints;


var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddValidation();

builder.Services.Configure<TableStorageOptions>(builder.Configuration.GetSection(TableStorageOptions.SectionName));

builder.Services.AddSingleton(sp =>
{
    var options = sp.GetRequiredService<IOptions<TableStorageOptions>>().Value;
    return new TableServiceClient(options.ConnectionString);
});
builder.Services.AddScoped<IProductTableService, ProductTableService>();


var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapProductEndpoints();

app.Run();
