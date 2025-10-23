using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DatDotNetTraining.RestApi.Controllers
{
    // https://localhost:3000/api/product
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProducts()
        {
            var products = new[]
            {
                new { Id = 1, Name = "Laptop", Price = 999.99 },
                new { Id = 2, Name = "Smartphone", Price = 499.99 },
                new { Id = 3, Name = "Tablet", Price = 299.99 }
            };
            return Ok(products);
        }
    }
}
