using InvoiceProject.Data;
using InvoiceProject.Models;
using InvoiceProject.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _service;

        public ProductController(IProductService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            try
            {
                var products = await _service.GetProducts();
                return Ok(products);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public IActionResult AddProduct(Product product)
        {
            var result = _service.AddProduct(product);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateProduct(int id, Product product)
        {
            var result = _service.UpdateProduct(id, product);
            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult DetailById(int id)
        {
            var item = _service.GetById(id);
            if (item == null)
                return NotFound();

            return Ok(item);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteProduct(int id)
        {
            var result = _service.DeleteProduct(id);
            if (!result) return NotFound();

            return Ok();
        }
    }
}


//[ApiController]
//[Route("api/[controller]")]
//public class ProductController : Controller
//{

//    private readonly ApplicationDbContext _context;

//    public ProductController(ApplicationDbContext context)
//    {
//        _context = context;
//    }

//    [HttpGet]
//    public async Task<IActionResult> GetProducts()
//    {
//        try
//        {
//            var products = await _context.Products.ToListAsync();
//            return Ok(products);
//        }
//        catch (Exception ex)
//        {
//            return StatusCode(500, ex.Message);
//        }
//    }

//    [HttpPost]
//    public IActionResult AddProduct(Product product)
//    {
//        _context.Products.Add(product);
//        _context.SaveChanges();
//        return Ok(product);
//    }

//    [HttpPut("{id}")]
//    public IActionResult UpdateProduct(int id, Product product)
//    {
//        var existing = _context.Products.Find(id);
//        if (existing == null) return NotFound();

//        _context.Entry(existing).CurrentValues.SetValues(product);
//        _context.SaveChanges();

//        return Ok(existing);
//    }

//    [HttpGet("{id}")]
//    public IActionResult DetailById(int id)
//    {
//        var item = _context.Products.FirstOrDefault(i => i.Id == id);
//        if (item == null)
//        {
//            return NotFound();
//        }
//        return Ok(item);
//    }

//    [HttpDelete("{id}")]
//    public IActionResult DeleteProduct(int id)
//    {
//        var product = _context.Products.Find(id);
//        if (product == null) return NotFound();

//        _context.Products.Remove(product);
//        _context.SaveChanges();

//        return Ok();
//    }
//}