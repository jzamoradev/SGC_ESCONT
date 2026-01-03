using Microsoft.AspNetCore.Mvc;
using SGC_ESCONT.Web.Models;

namespace SGC_ESCONT.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAll()
    {
        var products = new List<Product>
        {
            new() { Id = 1, Name = "Producto A", Price = 10000m },
            new() { Id = 2, Name = "Producto B", Price = 25000m },
        };

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Product> GetById(int id)
    {
        var product = new Product { Id = id, Name = $"Producto {id}", Price = 1000m * id };
        return Ok(product);
    }
}
