using MyApp.Shared.Models;
using Microsoft.Extensions.Caching.Memory;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddMemoryCache();

// 1. Add CORS Services
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClient",
        policy =>
        {
            policy.WithOrigins("http://localhost:5259") 
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

app.UseCors("AllowClient");

app.MapGet("/api/products", (IMemoryCache cache) =>
{
    const string cacheKey = "products_list";

    // Try to get from cache
    if (!cache.TryGetValue(cacheKey, out Product[]? cachedProducts))
    {
        // If not in cache, generate data (simulating DB call)
        cachedProducts = new[]
        {
            new Product { Id = 1, Name = "Laptop", Price = 1200.50m, Stock = 25, Category = new Category { Id = 101, Name = "Electronics" } },
            new Product { Id = 2, Name = "Headphones", Price = 50.00m, Stock = 100, Category = new Category { Id = 102, Name = "Accessories" } },
            new Product { Id = 3, Name = "Unknown", Price = 0.00m, Stock = 1, Category = (Category?)null }
        };

        // Set cache with absolute expiration (e.g., 5 minutes)
        cache.Set(
            cacheKey, 
            cachedProducts, 
            TimeSpan.FromMinutes(5) 
        );
        
        // Optional: Add a sliding expiration to keep it alive if accessed frequently
        cache.Set(cacheKey, cachedProducts, new MemoryCacheEntryOptions { SlidingExpiration = TimeSpan.FromMinutes(2) });
    }

    return cachedProducts;
});

app.Run();