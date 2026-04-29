using Common.DTO;
using Common.ResponseDTO;
using Database.Data;
using Database.Models;
using Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillController : ControllerBase
    {
        private readonly IBillService _service;

        public BillController(IBillService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BillResponseDTO>>> GetAll()
        {
            return Ok(await _service.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var data = await _service.GetById(id);
            if (data == null) return NotFound();

            return Ok(data);
        }

        [HttpGet("ByCustomer/{customerId}")]
        public async Task<IActionResult> GetByCustomerId(int customerId)
        {
            return Ok(await _service.GetByCustomerId(customerId));
        }

        [HttpPost]
        public async Task<ActionResult> Create(BillRequestDTO model)
        {
            var data = await _service.Create(model);
            return Ok(data);
        }

        [HttpPost("bulk")]
        public async Task<ActionResult> CreateBulk(List<BillRequestDTO> models)
        {
            return Ok(await _service.CreateBulk(models));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, BillRequestDTO model)
        {
            var result = await _service.Update(id, model);

            if (result == null)
                return BadRequest("ID mismatch or not found");

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _service.Delete(id);
            if (!result) return NotFound();

            return Ok();
        }

        [HttpGet("GetByInvoiceNo/{invoiceNo}")]
        public IActionResult GetByInvoiceNo(string invoiceNo)
        {
            return Ok(_service.GetByInvoiceNo(invoiceNo));
        }
    }
}

//[Route("api/[controller]")]
//[ApiController]
//public class BillController : ControllerBase
//{
//    private readonly ApplicationDbContext _context;

//    public BillController(ApplicationDbContext context)
//    {
//        _context = context;
//    }

//    [HttpGet]
//    public async Task<ActionResult<IEnumerable<Bill>>> GetAll()
//    {
//        var data = await _context.Bills
//            .Include(b => b.Customer)  
//            .Include(b => b.Company)    
//            .Include(b => b.Product)   
//            .ToListAsync();

//        return Ok(data);
//    }

//    [HttpGet("{id}")]
//    public async Task<IActionResult> GetById(int id)
//    {
//        var data = await _context.Bills
//            .Include(b => b.Customer)
//            .Include(b => b.Company)
//            .Include(b => b.Product)
//            .FirstOrDefaultAsync(b => b.Id == id);

//        if (data == null)
//            return NotFound();

//        return Ok(data);
//    }

//    [HttpGet("ByCustomer/{customerId}")]
//    public async Task<IActionResult> GetByCustomerId(int customerId)
//    {
//        var data = await _context.Bills
//            .Include(b => b.Customer)
//            .Include(b => b.Company)
//            .Include(b => b.Product)
//            .Where(b => b.CustoId == customerId)
//            .ToListAsync();

//        return Ok(data);
//    }

//    [HttpPost]
//    public async Task<ActionResult> Create(Bill model)
//    {
//        await _context.Bills.AddAsync(model);
//        await _context.SaveChangesAsync();

//        var data = await _context.Bills
//            .Include(b => b.Customer)
//            .Include(b => b.Company)
//            .Include(b => b.Product)
//            .FirstOrDefaultAsync(b => b.Id == model.Id);

//        return Ok(data);
//    }

//    [HttpPost("bulk")]
//    public async Task<ActionResult> CreateBulk(List<Bill> models)
//    {
//        await _context.Bills.AddRangeAsync(models);
//        await _context.SaveChangesAsync();
//        return Ok(models);
//    }

//    [HttpPut("{id}")]
//    public async Task<ActionResult> Update(int id, Bill model)
//    {
//        if (id != model.Id)
//            return BadRequest("ID mismatch");

//        var data = await _context.Bills.FindAsync(id);
//        if (data == null)
//            return NotFound();

//        _context.Entry(data).CurrentValues.SetValues(model);
//        await _context.SaveChangesAsync();

//        var updated = await _context.Bills
//            .Include(b => b.Customer)
//            .Include(b => b.Company)
//            .Include(b => b.Product)
//            .FirstOrDefaultAsync(b => b.Id == id);

//        return Ok(updated);
//    }

//    [HttpDelete("{id}")]
//    public async Task<ActionResult> Delete(int id)
//    {
//        var data = await _context.Bills.FindAsync(id);
//        if (data == null)
//            return NotFound();

//        _context.Bills.Remove(data);
//        await _context.SaveChangesAsync();
//        return Ok();
//    }

//    [HttpGet("GetByInvoiceNo/{invoiceNo}")]
//    public IActionResult GetByInvoiceNo(string invoiceNo)
//    {
//        var data = _context.Bills
//            .Where(x => x.InvoiceNo == invoiceNo)
//            .ToList();

//        return Ok(data);
//    }
//}