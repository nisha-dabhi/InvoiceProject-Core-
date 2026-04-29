using Common.RequestDTO;
using Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
                                        
[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CompanyController : ControllerBase
{
    private readonly ICompanyService _service;

    public CompanyController(ICompanyService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetCompanies()
    {
        try
        {
            var compId = User.FindFirst("CompId")?.Value;

            if (compId == null)
                return Unauthorized();

            var companies = await _service.GetCompanies(int.Parse(compId));

            return Ok(companies);
        }
        catch (Exception ex)
        {
            return StatusCode(500, ex.Message);
        }
    }

    [HttpGet("my-company")]
    public async Task<IActionResult> GetMyCompany()
    {
        var compId = User.FindFirst("CompId")?.Value;

        if (compId == null)
            return Unauthorized();

        var company = await _service.GetMyCompany(int.Parse(compId));

        if (company == null)
            return NotFound();

        return Ok(company);
    }

    [HttpPut("my-company")]
    public async Task<IActionResult> UpdateMyCompany(CompanyRequestDTO model)
    {
        var compId = User.FindFirst("CompId")?.Value;

        if (compId == null)
            return Unauthorized();

        var company = await _service.UpdateMyCompany(int.Parse(compId), model);

        if (company == null)
            return NotFound();

        return Ok(company);
    }
}


//    using InvoiceProject.Data;
//    using InvoiceProject.Models;
//    using Microsoft.AspNetCore.Authorization;
//    using Microsoft.AspNetCore.Mvc;
//    using Microsoft.EntityFrameworkCore;

//    namespace InvoiceProject.Controllers
//    {
//        [Authorize]
//        [ApiController]
//        [Route("api/[controller]")]
//        public class CompanyController : ControllerBase
//        {
//            private readonly ApplicationDbContext _context;

//            public CompanyController(ApplicationDbContext context)
//            {
//               _context = context;
//            }

//            [HttpGet]
//            public async Task<IActionResult> GetCompanies()
//            {
//                try
//                {
//                var compId = User.FindFirst("CompId")?.Value;

//                if (compId == null)
//                    return Unauthorized();

//                var companies = await _context.Companies
//                    .Where(c => c.Id == int.Parse(compId))
//                    .ToListAsync();

//                return Ok(companies);
//            }
//                catch (Exception ex)
//                {
//                    return StatusCode(500, ex.Message);
//                }
//            }

//            [HttpGet("my-company")]
//            public async Task<IActionResult> GetMyCompany()
//            {
//                var compId = User.FindFirst("CompId")?.Value;

//                if (compId == null)
//                    return Unauthorized();

//                var company = await _context.Companies
//                    .FirstOrDefaultAsync(c => c.Id == int.Parse(compId));

//                if (company == null)
//                    return NotFound();

//                return Ok(company);
//            }
//            [HttpPut("my-company")]
//            public async Task<IActionResult> UpdateMyCompany(Company model)
//            {
//                var compId = User.FindFirst("CompId")?.Value;

//                if (compId == null)
//                    return Unauthorized();

//                var company = await _context.Companies
//                    .FirstOrDefaultAsync(c => c.Id == int.Parse(compId));

//                if (company == null)
//                    return NotFound();

//                company.CompanyName = model.CompanyName;
//                company.Phone = model.Phone;
//                company.Email = model.Email;
//                company.Address = model.Address; 

//                await _context.SaveChangesAsync();

//                return Ok(company);
//            }
//        }
//}
