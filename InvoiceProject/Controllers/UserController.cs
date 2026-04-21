using BCrypt.Net;
using InvoiceProject.Data;
using InvoiceProject.DTO;
using InvoiceProject.Models;
using InvoiceProject.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace InvoiceProject.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _service;

        public UserController(IUserService service)
        {
            _service = service;
        }

        [AllowAnonymous]
        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginRequestDTO model)
        {
            var result = await _service.Login(model);

            if (result == null)
                return Unauthorized(new { message = "Invalid email or password" });

            if (result.GetType().GetProperty("error") != null)
                return BadRequest(result);

            // return Ok(new { message = "Login successful", result });
            return Ok(result);
        }

        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDTO model)
        {
            var result = await _service.Register(model);

            if (result.GetType().GetProperty("error") != null)
                return BadRequest(result);

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            return Ok(await _service.GetUsers());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> DetailById(int id)
        {
            var user = await _service.GetById(id);
            if (user == null) return NotFound();
            return Ok(user);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var result = await _service.DeleteUser(id);
            if (!result) return NotFound();
            return Ok();
        }
    }

}


//[Authorize]
//[ApiController]
//[Route("api/[controller]")]
//public class UserController : Controller
//{
//    private readonly ApplicationDbContext _context;
//    private readonly IConfiguration _config;

//    public UserController(ApplicationDbContext context, IConfiguration config)
//    {
//        _context = context;
//        _config = config;
//    }

//    [AllowAnonymous]
//    [HttpPost("login")]
//    public async Task<IActionResult> Login(LoginRequestDTO model)
//    {
//        if (string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Password))
//            return BadRequest(new { message = "Email and password required" });

//        var email = model.Email.ToLower().Trim();

//        var user = await _context.Users
//             .IgnoreQueryFilters()
//            .FirstOrDefaultAsync(u => u.Email == model.Email);

//        if (user == null)
//            return Unauthorized(new { message = "Invalid email or password" });

//        bool isMatch = BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash);
//        if (!isMatch)
//            return Unauthorized(new { message = "Invalid email or password" });

//        var token = GenerateToken(user);

//        return Ok(new
//        {
//            message = "Login successful",
//            token = token,
//            user = new
//            {
//                user.Id,
//                user.FirstName,
//                user.LastName,
//                user.Email,
//                user.CompId
//            }
//        });
//    }
//    [AllowAnonymous]
//    [HttpPost("logout")]
//    public IActionResult Logout()
//    {
//        return Ok(new { message = "Logged out successfully" });
//    }

//    private string GenerateToken(User user)
//    {
//        var secret = _config["JwtSettings:Secret"]!;
//        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
//        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

//        var claims = new[]
//        {
//               new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
//               new Claim(ClaimTypes.Email, user.Email),
//               new Claim("FirstName", user.FirstName),
//               new Claim("CompId", user.CompId.ToString())
//            };

//        var token = new JwtSecurityToken(
//            claims: claims,
//            expires: DateTime.UtcNow.AddDays(
//                int.Parse(_config["JwtSettings:ExpiryDays"]!)),
//            signingCredentials: creds
//        );

//        return new JwtSecurityTokenHandler().WriteToken(token);
//    }

//    [HttpGet]
//    public async Task<IActionResult> GetUsers()
//    {
//        try
//        {
//            var users = await _context.Users.ToListAsync();

//            return Ok(users);
//        }
//        catch (Exception ex)
//        {
//            return StatusCode(500, ex.Message);
//        }
//    }

//    [HttpPost]
//    public IActionResult AddUser(UserRequestDTO model)
//    {
//        var user = new User
//        {
//            FirstName = model.FirstName,
//            LastName = model.LastName,
//            Email = model.Email,
//            Phone = model.Phone,
//            PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.PasswordHash),
//            CompId = model.CompId
//        };

//        _context.Users.Add(user);
//        _context.SaveChanges();

//        return Ok(new
//        {
//            user.Id,
//            user.FirstName,
//            user.LastName,
//            user.Email,
//            user.CompId
//        });
//    }

//    [HttpPut("{id}")]
//    public IActionResult UpdateUser(int id, UserRequestDTO model)
//    {
//        var existing = _context.Users.Find(id);
//        if (existing == null) return NotFound();

//        existing.FirstName = model.FirstName;
//        existing.LastName = model.LastName;
//        existing.Email = model.Email;
//        existing.Phone = model.Phone;
//        existing.CompId = model.CompId;

//        if (!string.IsNullOrEmpty(model.PasswordHash))
//        {
//            existing.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.PasswordHash);
//        }

//        _context.SaveChanges();

//        return Ok(existing);
//    }

//    [HttpGet("{id}")]
//    public IActionResult DetailById(int id)
//    {
//        var item = _context.Users.FirstOrDefault(i => i.Id == id);
//        if (item == null)
//        {
//            return NotFound();
//        }
//        return Ok(item);
//    }

//    [HttpDelete("{id}")]
//    public IActionResult DeleteUser(int id)
//    {
//        var user = _context.Users.Find(id);
//        if (user == null) return NotFound();

//        _context.Users.Remove(user);
//        _context.SaveChanges();

//        return Ok();
//    }

//    [HttpGet("me")]
//    public async Task<IActionResult> GetLoggedInUser()
//    {
//        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

//        if (userId == null)
//            return Unauthorized();

//        var user = await _context.Users.FindAsync(int.Parse(userId));

//        if (user == null)
//            return NotFound();

//        return Ok(user);
//    }

//    [HttpPut("me")]
//    public async Task<IActionResult> UpdateLoggedInUser(UserRequestDTO model)
//    {
//        var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

//        if (userId == null)
//            return Unauthorized();

//        var user = await _context.Users.FindAsync(int.Parse(userId));

//        if (user == null)
//            return NotFound();

//        user.FirstName = model.FirstName;
//        user.LastName = model.LastName;
//        user.Email = model.Email;
//        user.Phone = model.Phone;

//        if (!string.IsNullOrEmpty(model.PasswordHash))
//        {
//            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.PasswordHash);
//        }

//        await _context.SaveChangesAsync();

//        return Ok(user);
//    }

//    [AllowAnonymous]
//    [HttpPost("register")]
//    public async Task<IActionResult> Register(RegisterDTO model)
//    {
//        try
//        {

//            var email = model.Email.ToLower().Trim();
//            if (_context.Users
//                 .IgnoreQueryFilters()
//                 .Any(u => u.Email.ToLower() == email))
//            {
//                return BadRequest(new { message = "Email already exists" });
//            }
//            var company = new Company
//            {
//                CompanyName = model.CompanyName,
//                Email = model.CompanyEmail,
//                Phone = model.CompanyPhone,
//                Address = model.Address
//            };

//            _context.Companies.Add(company);
//            await _context.SaveChangesAsync();

//            var user = new User
//            {
//                FirstName = model.FirstName,
//                LastName = model.LastName,
//                Email = model.Email,
//                Phone = model.Phone,
//                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
//                CompId = company.Id
//            };

//            _context.Users.Add(user);
//            await _context.SaveChangesAsync();

//            return Ok(new { message = "Registered Successfully" });
//        }
//        catch (Exception ex)
//        {
//            return StatusCode(500, new { message = ex.InnerException?.Message ?? ex.Message });
//        }

//    }
//}