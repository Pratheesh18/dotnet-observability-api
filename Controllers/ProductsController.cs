using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductsApi.Data;
using ProductsApi.Models;

namespace ProductsApi.Controllers;


[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    private readonly ILogger<ProductsController> _logger;
    
    public ProductsController(ApplicationDbContext context , ILogger<ProductsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    // public ProductsController(ILogger<ProductsController> logger)
    // {
    //     _logger = logger;
    // }

    // GET : api/products
    [HttpGet]
    public async Task <ActionResult <IEnumerable<Product>>> GetProducts()
    {
        var products = await _context.Products.ToListAsync();

        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task <ActionResult<Product>> GetProduct(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if(product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }

    //POST : create a product
    [HttpPost]
    public async Task <ActionResult<Product>> CreateProduct(Product product)
    {
        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Creating a new product : {ProductName}",product.Name);

        return CreatedAtAction(
            nameof(GetProduct),
            new {id=product.Id},
            product
        );
    }

    //PUT : Update a product
    [HttpPut("{id}")]
    public async Task <IActionResult> UpdateProduct(int id , Product product)
    {
        if (id != product.Id)
        {
            return BadRequest();
        }

        var existingProduct = await _context.Products.FindAsync(id);

        if(existingProduct == null)
        {
            return NotFound();
        }

        existingProduct.Name = product.Name;
        existingProduct.Price = product.Price;
        existingProduct.Stock = product.Stock;

        await _context.SaveChangesAsync();

        return NoContent(); 
    }

    //Delete : Delete a product

    [HttpDelete("{id}")]
    public async Task <IActionResult> DeleteProduct(int id)
    {
        var product = await _context.Products.FindAsync();
        if(product == null)
        {
            return NotFound();
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return NoContent();
    }

}
