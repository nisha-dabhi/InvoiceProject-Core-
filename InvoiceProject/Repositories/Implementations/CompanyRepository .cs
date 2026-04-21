using InvoiceProject.Data;
using InvoiceProject.Models;
using InvoiceProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Repositories.Implementations
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly ApplicationDbContext _context;

        public CompanyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Company>> GetCompanies(int compId)
        {
            return await _context.Companies
                .Where(c => c.Id == compId)
                .ToListAsync();
        }

        public async Task<Company> GetMyCompany(int compId)
        {
            return await _context.Companies
                .FirstOrDefaultAsync(c => c.Id == compId);
        }

        public async Task<Company> UpdateMyCompany(int compId, Company model)
        {
            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.Id == compId);

            if (company == null)
                return null;

            company.CompanyName = model.CompanyName;
            company.Phone = model.Phone;
            company.Email = model.Email;
            company.Address = model.Address;

            await _context.SaveChangesAsync();

            return company;
        }
    }
}
