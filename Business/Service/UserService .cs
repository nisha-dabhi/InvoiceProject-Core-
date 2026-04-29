using Common.DTO;
using Common.RequestDTO;
using Common.ResponseDTO;
using Database.Models;
using Interfaces.Repositories;
using Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace InvoiceProject.Services.Implementations
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IConfiguration _config;

        public UserService(IUserRepository repo, IConfiguration config)
        {
            _repo = repo;
            _config = config;
        }

        public async Task<object> Login(LoginRequestDTO model)
        {
            if (string.IsNullOrEmpty(model.Email) || string.IsNullOrEmpty(model.Password))
                return new { error = "Email and password required" };

            var user = await _repo.GetByEmail(model.Email.ToLower().Trim());
            if (user == null) return null;

            bool isMatch = BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash);
            if (!isMatch) return null;

            var token = GenerateToken(user);

            return new
            {
                token,
                user = new
                {
                    user.Id,
                    user.FirstName,
                    user.LastName,
                    user.Email,
                    user.CompId
                }
            };
        }

        //public async Task<object> Register(RegisterDTO model)
        //{
        //    var email = model.Email.ToLower().Trim();

        //    if (await _repo.EmailExists(email))
        //        return new { error = "Email already exists" };

        //    var companyDTO = new CompanyRequestDTO
        //    {
        //        CompanyName = model.CompanyName,
        //        Email = model.CompanyEmail,
        //        Phone = model.CompanyPhone,
        //        Address = model.Address
        //    };

        //    await _repo.AddCompany(companyDTO);
        //    await _repo.Save();

        //    var userDTO = new UserRequestDTO
        //    {
        //        FirstName = model.FirstName,
        //        LastName = model.LastName,
        //        Email = model.Email,
        //        Phone = model.Phone,
        //        PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
        //        CompId = 0
        //    };

        //    await _repo.AddUser(userDTO);
        //    await _repo.Save();

        //    return new { message = "Registered Successfully" };
        //}

        public async Task<object> Register(RegisterDTO model)
        {
            var email = model.Email.ToLower().Trim();

            if (await _repo.EmailExists(email))
                return new { error = "Email already exists" };

            var companyDTO = new CompanyRequestDTO
            {
                CompanyName = model.CompanyName,
                Email = model.CompanyEmail,
                Phone = model.CompanyPhone,
                Address = model.Address
            };

            var companyId = await _repo.AddCompany(companyDTO);

            var userDTO = new UserRequestDTO
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Email = model.Email,
                Phone = model.Phone,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                CompId = companyId
            };

            await _repo.AddUser(userDTO);
            await _repo.Save();

            return new { message = "Registered Successfully" };
        }

        public async Task<List<UserResponseDTO>> GetUsers()
        {
            return await _repo.GetUsers();
        }

        public async Task<UserResponseDTO> GetById(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task<object> AddUser(UserRequestDTO model)
        {
            model.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.PasswordHash);
            await _repo.AddUser(model);
            await _repo.Save();
            return new { message = "User added successfully" };
        }

        public async Task<UserResponseDTO> UpdateUser(int id, UserRequestDTO model)
        {
            var existing = await _repo.GetById(id);
            if (existing == null) return null;

            if (!string.IsNullOrEmpty(model.PasswordHash))
                model.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.PasswordHash);

            existing.FirstName = model.FirstName;
            existing.LastName = model.LastName;
            existing.Email = model.Email;
            existing.Phone = model.Phone;
            existing.CompId = model.CompId;
            existing.PasswordHash = model.PasswordHash;

            await _repo.AddUser(model);
            await _repo.Save();
            return existing;
        }

        public async Task<bool> DeleteUser(int id)
        {
            var user = await _repo.GetById(id);
            if (user == null) return false;
            await _repo.DeleteUser(id);
            await _repo.Save();
            return true;
        }

        public async Task<UserResponseDTO> GetLoggedInUser(int userId)
        {
            return await _repo.GetById(userId);
        }

        public async Task<UserResponseDTO> UpdateLoggedInUser(int userId, UserRequestDTO model)
        {
            var user = await _repo.GetById(userId);
            if (user == null) return null;

            if (!string.IsNullOrEmpty(model.PasswordHash))
                model.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.PasswordHash);

            user.FirstName = model.FirstName;
            user.LastName = model.LastName;
            user.Email = model.Email;
            user.Phone = model.Phone;
            user.PasswordHash = model.PasswordHash;

            await _repo.Save();
            return user;
        }

        private string GenerateToken(UserResponseDTO user)
        {
            var secret = _config["JwtSettings:Secret"]!;
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim("FirstName", user.FirstName),
                new Claim("CompId", user.CompId.ToString())
            };

            var token = new JwtSecurityToken(
                claims: claims,
                expires: DateTime.UtcNow.AddDays(int.Parse(_config["JwtSettings:ExpiryDays"]!)),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}