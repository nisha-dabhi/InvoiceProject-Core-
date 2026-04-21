using InvoiceProject.Data;
using InvoiceProject.Models;
using InvoiceProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetByEmail(string email)
        {
            return await _context.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<List<User>> GetUsers()
        {
            return await _context.Users.ToListAsync();
        }

        public async Task<User> GetById(int id)
        {
            return await _context.Users.FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task AddUser(User user)
        {
            _context.Users.Add(user);
        }

        public async Task DeleteUser(User user)
        {
            _context.Users.Remove(user);
        }

        public async Task<bool> EmailExists(string email)
        {
            return _context.Users
                .IgnoreQueryFilters()
                .Any(u => u.Email.ToLower() == email);
        }

        public async Task AddCompany(Company company)
        {
            _context.Companies.Add(company);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
