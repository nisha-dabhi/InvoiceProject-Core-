using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using InvoiceProject.Models;
using InvoiceProject.Data;
using static InvoiceProject.DTO.SettingsDTO;
using InvoiceProject.Services.Interfaces;

namespace InvoiceProject.Services.Implementations
{
    public class SettingsService : ISettingsService
    {
        private readonly ApplicationDbContext _db;
        private readonly IPasswordHasher<User> _passwordHasher;

        public SettingsService(ApplicationDbContext db, IPasswordHasher<User> passwordHasher)
        {
            _db = db;
            _passwordHasher = passwordHasher;
        }

        public async Task<UserSettingsDto> GetUserSettingsAsync(int userId)
        {
            var user = await _db.Users.FindAsync(userId)
                ?? throw new Exception("User not found");

            return new UserSettingsDto
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                Phone = user.Phone ?? "",
                Email = user.Email ?? ""
            };
        }

        public async Task UpdateUserSettingsAsync(int userId, UserSettingsDto dto)
        {
            var user = await _db.Users.FindAsync(userId);

            if (user == null)
                throw new Exception("User not found");

            user.FirstName = dto.FirstName;
            user.LastName = dto.LastName;
            user.Phone = dto.Phone;
            user.Email = dto.Email;

            if (!string.IsNullOrEmpty(dto.NewPassword))
            {
                if (string.IsNullOrEmpty(dto.OldPassword))
                    throw new Exception("Old password is required");

                if (string.IsNullOrEmpty(user.PasswordHash))
                    throw new Exception("User password is not set");

                bool isValid = BCrypt.Net.BCrypt.Verify(dto.OldPassword, user.PasswordHash);

                if (!isValid)
                    throw new Exception("Old password is incorrect");

                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
            }

            await _db.SaveChangesAsync();
        }

        public async Task<CompanySettingsDto> GetCompanySettingsAsync(int userId)
        {
            var user = await _db.Users
                .IgnoreQueryFilters()
                .Include(x => x.Company)
                .FirstOrDefaultAsync(x => x.Id == userId)
                ?? throw new Exception("User not found");

            var company = user.Company
                ?? throw new Exception("Company not found");

            return new CompanySettingsDto
            {
                CompanyName = company.CompanyName,
                Phone = company.Phone,
                Email = company.Email,
                Address = company.Address
            };
        }

        public async Task UpdateCompanySettingsAsync(int userId, CompanySettingsDto dto)
        {
            var user = await _db.Users
                .IgnoreQueryFilters()
                .Include(x => x.Company)
                .FirstOrDefaultAsync(x => x.Id == userId)
                ?? throw new Exception("User not found");

            var company = user.Company
                ?? throw new Exception("Company not found");

            company.CompanyName = dto.CompanyName;
            company.Phone = dto.Phone;
            company.Email = dto.Email;
            company.Address = dto.Address;

            await _db.SaveChangesAsync();
        }
    }
}