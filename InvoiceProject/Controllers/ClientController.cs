using InvoiceProject.Data;
using InvoiceProject.DTO;
using InvoiceProject.Models;
using InvoiceProject.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientController : ControllerBase
    {
        private readonly IClientService _service;

        public ClientController(IClientService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetClients()
        {
            try
            {
                var clients = await _service.GetClients();
                return Ok(clients);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public IActionResult AddClient(Client client)
        {
            var result = _service.AddClient(client);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateClient(int id, Client client)
        {
            var result = _service.UpdateClient(id, client);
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
        public IActionResult DeleteClient(int id)
        {
            var result = _service.DeleteClient(id);
            if (!result) return NotFound();

            return Ok();
        }
    }
}

//[ApiController]
//[Route("api/[controller]")]
//public class ClientController : Controller
//{
//    private readonly ApplicationDbContext _context;

//    public ClientController(ApplicationDbContext context)
//    {
//        _context = context;
//    }

//    [HttpGet]
//    public async Task<IActionResult> GetClients()
//    {
//        try
//        {
//            var clients = await _context.Clients.ToListAsync();
//            return Ok(clients);
//        }
//        catch (Exception ex)
//        {
//            return StatusCode(500, ex.Message);
//        }
//    }

//    [HttpPost]
//    public IActionResult AddClient(Client client)
//    {
//        _context.Clients.Add(client);
//        _context.SaveChanges();
//        return Ok(client);
//    }

//    [HttpPut("{id}")]
//    public IActionResult UpdateClient(int id, Client client)
//    {
//        var existing = _context.Clients.Find(id);
//        if (existing == null) return NotFound();

//        _context.Entry(existing).CurrentValues.SetValues(client);
//        _context.SaveChanges();

//        return Ok(existing);
//    }


//    [HttpGet("{id}")]
//    public IActionResult DetailById(int id)
//    {
//        var item = _context.Clients.FirstOrDefault(i => i.Id == id);
//        if (item == null)
//        {
//            return NotFound();
//        }
//        return Ok(item);
//    }

//    [HttpDelete("{id}")]
//    public IActionResult DeleteClient(int id)
//    {
//        var client = _context.Clients.Find(id);
//        if (client == null) return NotFound();

//        _context.Clients.Remove(client);
//        _context.SaveChanges();

//        return Ok();
//    }
//}
