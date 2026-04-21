using InvoiceProject.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static InvoiceProject.DTO.SettingsDTO;

namespace InvoiceProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SettingController : ControllerBase
    {
        private readonly ISettingsService _settingsService;

        public SettingController(ISettingsService settingsService)
        {
            _settingsService = settingsService;
        }

        private int UserId =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        private int CompId =>
            int.Parse(User.FindFirst("CompId")!.Value);


        [HttpGet("user")]
        public async Task<ActionResult<UserSettingsDto>> GetUser()
        {
            var result = await _settingsService.GetUserSettingsAsync(UserId);
            return Ok(result);
        }

        [HttpPut("user")]
        public async Task<IActionResult> UpdateUser([FromBody] UserSettingsDto dto)
        {
            await _settingsService.UpdateUserSettingsAsync(UserId, dto);
            return NoContent();
        }


        [HttpGet("company")]
        public async Task<ActionResult<CompanySettingsDto>> GetCompany()
        {
            var result = await _settingsService.GetCompanySettingsAsync(CompId);
            return Ok(result);
        }

        [HttpPut("company")]
        public async Task<IActionResult> UpdateCompany([FromBody] CompanySettingsDto dto)
        {
            await _settingsService.UpdateCompanySettingsAsync(CompId, dto);
            return NoContent();
        }
    }
}