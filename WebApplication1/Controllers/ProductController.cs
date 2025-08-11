using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly ProductService _productService;
    public ProductController(ProductService productService) => this._productService = productService;
    
    [HttpGet]
    public IActionResult GetAll() => Ok(_productService.GetProducts());

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var product = _productService.GetProduct(id);
        if (product == null)
        {
            return StatusCode(201, new
            {
                code = 201,
                message = "Product not found!"
            });
        }
        return Ok(product);
    }

    [HttpPost]
    public IActionResult SaveProduct(Product product)
    {
        _productService.CreateProduct(product);
        return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
    }




}