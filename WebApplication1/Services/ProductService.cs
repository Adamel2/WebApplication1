using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services;

public class ProductService
{
    private readonly ProductRepository _productRepository;

    public ProductService(ProductRepository productRepository)
    {
        this._productRepository = productRepository;
    }
    
    public List<Product> GetProducts() => this._productRepository.GetAll();
    
    public Product? GetProduct(int id) =>  this._productRepository.GetById(id);

    public void CreateProduct(Product product) => this._productRepository.AddProduct(product);


}