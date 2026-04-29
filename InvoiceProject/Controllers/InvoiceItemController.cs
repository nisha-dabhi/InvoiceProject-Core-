using Common.RequestDTO;
using Common.ResponseDTO;
using Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceProject.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceItemController : ControllerBase
    {
        private readonly IInvoiceItemService _service;

        public InvoiceItemController(IInvoiceItemService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<InvoiceItemResponseDTO>>> GetAll()
        {
            return Ok(await _service.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByInvoiceId(int id)
        {
            return Ok(await _service.GetByInvoiceId(id));
        }

        [HttpPost]
        public async Task<ActionResult> Create(List<InvoiceItemRequestDTO> model)
        {
            return Ok(await _service.Create(model));
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, InvoiceItemRequestDTO model)
        {
            var result = await _service.Update(id, model);
            if (result == null) return BadRequest();
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var result = await _service.Delete(id);
            if (!result) return NotFound();
            return Ok();
        }
    }
}

//[Route("api/[controller]")]
//[ApiController]
//public class InvoiceItemController : ControllerBase
//{
//    private readonly ApplicationDbContext _context;

//    public InvoiceItemController(ApplicationDbContext context)
//    {
//        _context = context;
//    }

//    [HttpGet]
//    public async Task<ActionResult<IEnumerable<InvoiceItem>>> GetAll()
//    {
//        var data = await _context.InvoicesItems.ToListAsync();

//        return Ok(data);
//    }

//    [HttpGet("{id}")]
//    public async Task<IActionResult> GetByInvoiceId(int id)
//    {
//        var data = await _context.InvoicesItems
//            .Include(i => i.Company)
//            .Include(i => i.Client)
//            .Include(i => i.Invoice)
//            .Where(i => i.InvoiceId == id)
//            .ToListAsync();

//        return Ok(data);
//    }

//    [HttpPost]
//    public async Task<ActionResult> Create(List<InvoiceItem> model)
//    {
//        await _context.InvoicesItems.AddRangeAsync(model);
//        await _context.SaveChangesAsync();
//        return Ok(model);
//    }

//    [HttpPut("{id}")]
//    public async Task<ActionResult> Update(int id, InvoiceItem model)
//    {
//        if (id != model.Id)
//            return BadRequest();

//        var data = await _context.InvoicesItems.FindAsync(id);
//        if (data == null)
//            return NotFound();

//        _context.Entry(data).CurrentValues.SetValues(model);
//        await _context.SaveChangesAsync();

//        return Ok(data);
//    }

//    [HttpDelete("{id}")]
//    public async Task<ActionResult> Delete(int id)
//    {
//        var data = await _context.InvoicesItems.FindAsync(id);
//        if (data == null)
//            return NotFound();

//        _context.InvoicesItems.Remove(data);
//        await _context.SaveChangesAsync();

//        return Ok();
//    }
//}