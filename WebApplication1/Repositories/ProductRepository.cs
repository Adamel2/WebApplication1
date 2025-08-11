using WebApplication1.Models;

namespace WebApplication1.Repositories;

public class ProductRepository
{
    private readonly List<Product> _products = new()
    {
        new Product { Id = 1, Name = "Laptop", Price = 1500 },
        new Product { Id = 1, Name = "Mouse", Price = 25 }
    };

    public List<Product> GetAll() => _products;

    public Product? GetById(int id)
    {
        return _products.FirstOrDefault(p => p.Id == id);
    }

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }
}