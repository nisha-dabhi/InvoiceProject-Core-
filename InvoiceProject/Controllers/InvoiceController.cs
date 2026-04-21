using InvoiceProject.Data;
using InvoiceProject.Models;
using InvoiceProject.Services.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InvoiceController : ControllerBase
    {
        private readonly IInvoiceService _service;

        public InvoiceController(IInvoiceService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetItems()
        {
            try
            {
                var items = await _service.GetAll();
                return Ok(items);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> DetailById(int id)
        {
            var item = await _service.GetById(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> AddItems(Invoice item)
        {
            return Ok(await _service.Add(item));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateItems(int id, Invoice item)
        {
            await _service.Update(id, item);
            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteItem(int id)
        {
            var result = await _service.Delete(id);
            if (!result) return NotFound();
            return Ok();
        }
    }
}

//[ApiController]
//[Route("api/[controller]")]
//public class InvoiceController : Controller
//{

//    private readonly ApplicationDbContext _context;

//    public InvoiceController(ApplicationDbContext context)
//    {
//        _context = context;
//    }

//    [HttpGet]
//    public async Task<IActionResult> GetItems()
//    {
//        try
//        {
//            var items = await _context.Invoices.ToListAsync();
//            return Ok(items);
//        }
//        catch (Exception ex)
//        {
//            return StatusCode(500, ex.Message);
//        }
//    }

//    [HttpPost]
//    public IActionResult AddItems(Invoice item)
//    {
//        _context.Invoices.Add(item);
//        _context.SaveChanges();
//        return Ok(item);
//    }

//    [HttpPut("{id}")]
//    public IActionResult UpdateItems(int id, Invoice item)
//    {
//        var existing = _context.Invoices.Find(id);
//        if (existing == null) return NotFound();

//        _context.Entry(existing).CurrentValues.SetValues(item);
//        _context.SaveChanges();

//        return Ok(existing);
//    }

//    [HttpGet("{id}")]
//    public IActionResult DetailById(int id)
//    {
//        var item = _context.Invoices.FirstOrDefault(i => i.Id == id); 
//        if (item == null)
//        {
//            return NotFound();
//        }
//        return Ok(item);
//    }

//    [HttpDelete("{id}")]
//    public IActionResult DeleteItem(int id)
//    {
//        var item = _context.Invoices.Find(id);
//        if (item == null) return NotFound();

//        _context.Invoices.Remove(item);
//        _context.SaveChanges();

//        return Ok();
//    }
//}