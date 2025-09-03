using MvcShop.Models;

namespace MvcShop.Services;

public sealed class InMemoryProductRepository : IProductRepository
{
    private static readonly List<Product> _data =
    [
        new() { Id = 1, Name = "iPhone 15", Price = 25000000m, Category = "Phone" },
        new() { Id = 2, Name = "Samsung Galaxy S23", Price = 20000000m, Category = "Phone" },
        new() { Id = 3, Name = "Xiaomi Redmi Note 12", Price = 7000000m, Category = "Phone" },
        new() { Id = 4, Name = "Dell XPS 13", Price = 30000000m, Category = "Laptop" },
        new() { Id = 5, Name = "Logitech MX Master 3", Price = 2500000m, Category = "Accessory" },
    ];

    public IReadOnlyList<Product> GetAll() => _data;
    public Product? GetById(int id) => _data.FirstOrDefault(p => p.Id == id);
}
