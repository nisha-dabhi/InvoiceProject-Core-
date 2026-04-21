using InvoiceProject.Data;
using InvoiceProject.Models;
using InvoiceProject.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerController : ControllerBase
    {
        private readonly ICustomerService _service;

        public CustomerController(ICustomerService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetCustomers()
        {
            try
            {
                var customers = await _service.GetCustomers();
                return Ok(customers);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public IActionResult AddCustomer(Customer customer)
        {
            var result = _service.AddCustomer(customer);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateCustomer(int id, Customer customer)
        {
            var result = _service.UpdateCustomer(id, customer);
            if (result == null) return NotFound();

            return Ok(result);
        }

        [HttpGet("{id}")]
        public IActionResult DetailById(int id)
        {
            var customer = _service.GetById(id);
            if (customer == null) return NotFound();

            return Ok(customer);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCustomer(int id)
        {
            var result = _service.DeleteCustomer(id);
            if (!result) return NotFound();

            return Ok();
        }
    }
}

//[ApiController]
//[Route("api/[controller]")]
//public class CustomerController : Controller
//{
//    private readonly ApplicationDbContext _context;

//    public CustomerController(ApplicationDbContext context)
//    {
//        _context = context;
//    }

//    [HttpGet]
//    public async Task<IActionResult> GetCustomers()
//    {
//        try
//        {
//            var customers = await _context.Customers
//                .Include(c => c.Company)  
//                .ToListAsync();
//            return Ok(customers);
//        }
//        catch (Exception ex)
//        {
//            return StatusCode(500, ex.Message);
//        }
//    }

//    [HttpPost]
//    public IActionResult AddCustomer(Customer customer)
//    {
//        if (customer.CompId != null)
//        {
//            var company = _context.Companies.Find(customer.CompId);
//            if (company != null)
//                customer.CompanyName = company.CompanyName;
//        }

//        _context.Customers.Add(customer);
//        _context.SaveChanges();
//        return Ok(customer);
//    }

//    [HttpPut("{id}")]
//    public IActionResult UpdateCustomer(int id, Customer customer)
//    {
//        var existing = _context.Customers.Find(id);
//        if (existing == null) return NotFound();

//        if (customer.CompId != null)
//        {
//            var company = _context.Companies.Find(customer.CompId);
//            if (company != null)
//                customer.CompanyName = company.CompanyName;
//        }

//        _context.Entry(existing).CurrentValues.SetValues(customer);
//        _context.SaveChanges();
//        return Ok(existing);
//    }

//    [HttpGet("{id}")]
//    public IActionResult DetailById(int id)
//    {
//        var customer = _context.Customers
//            .Include(c => c.Company)   
//            .FirstOrDefault(i => i.Id == id);

//        if (customer == null) return NotFound();
//        return Ok(customer);
//    }

//    [HttpDelete("{id}")]
//    public IActionResult DeleteCustomer(int id)
//    {
//        var customer = _context.Customers.Find(id);
//        if (customer == null) return NotFound();
//        _context.Customers.Remove(customer);
//        _context.SaveChanges();
//        return Ok();
//    }
//}