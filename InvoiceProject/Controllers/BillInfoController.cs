using InvoiceProject.Data;
using InvoiceProject.Models;
using InvoiceProject.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BillInfoController : ControllerBase
    {
        private readonly IBillInfoService _service;

        public BillInfoController(IBillInfoService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult> GetAllInfo()
        {
            return Ok(await _service.GetAllInfo());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetInfoById(int id)
        {
            var data = await _service.GetById(id);
            if (data == null) return NotFound();

            return Ok(data);
        }

        [HttpPost]
        public async Task<ActionResult> Create(BillInfo model)
        {
            return Ok(await _service.Create(model));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, BillInfo model)
        {
            var result = await _service.Update(id, model);

            if (result == null)
                return BadRequest("ID mismatch or not found");

            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteInfo(int id)
        {
            var result = await _service.Delete(id);
            if (!result) return NotFound();

            return Ok();
        }
    }
}

//[Route("api/[controller]")]
//[ApiController]
//public class BillInfoController : ControllerBase
//{
//    private readonly ApplicationDbContext _context;

//    public BillInfoController(ApplicationDbContext context)
//    {
//        _context = context;
//    }

//    [HttpGet]
//    public async Task<ActionResult> GetAllInfo()
//    {
//        var data = await _context.BillInfos
//            .GroupBy(b => new { b.InvoiceNo, b.Date, b.DueDate, b.CompanyName, b.ClientName })
//            .Select(g => new
//            {
//                id = g.Min(b => b.Id),
//                invoiceNo = g.Key.InvoiceNo,
//                date = g.Key.Date,
//                dueDate = g.Key.DueDate,
//                companyName = g.Key.CompanyName,
//                clientName = g.Key.ClientName,
//                amount = g.Sum(b => b.Amount)
//            })
//            .OrderBy(b => b.invoiceNo)
//            .ToListAsync();

//        return Ok(data);
//    }

//    [HttpGet("{id}")]
//    public async Task<IActionResult> GetInfoById(int id)
//    {
//        var data = await _context.BillInfos.FindAsync(id);
//        if (data == null) return NotFound();
//        return Ok(data);
//    }

//    [HttpPost]
//    public async Task<ActionResult> Create(BillInfo model)
//    {
//        await _context.BillInfos.AddAsync(model);
//        await _context.SaveChangesAsync();
//        return Ok(model);
//    }

//    [HttpPut("{id}")]
//    public async Task<ActionResult> Update(int id, BillInfo model)
//    {
//        if (id != model.Id) return BadRequest("ID mismatch");

//        var data = await _context.BillInfos.FindAsync(id);
//        if (data == null) return NotFound();

//        _context.Entry(data).CurrentValues.SetValues(model);
//        await _context.SaveChangesAsync();
//        return Ok(data);
//    }

//    [HttpDelete("{id}")]
//    public async Task<ActionResult> DeleteInfo(int id)
//    {
//        var data = await _context.BillInfos.FindAsync(id);
//        if (data == null) return NotFound();

//        _context.BillInfos.Remove(data);
//        await _context.SaveChangesAsync();
//        return Ok();
//    }
//}