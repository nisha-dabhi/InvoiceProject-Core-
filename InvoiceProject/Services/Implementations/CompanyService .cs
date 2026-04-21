using InvoiceProject.Models;
using InvoiceProject.Repositories.Interfaces;
using InvoiceProject.Services.Interfaces;

namespace InvoiceProject.Services.Implementations
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _repo;

        public CompanyService(ICompanyRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Company>> GetCompanies(int compId)
        {
            return await _repo.GetCompanies(compId);
        }

        public async Task<Company> GetMyCompany(int compId)
        {
            return await _repo.GetMyCompany(compId);
        }

        public async Task<Company> UpdateMyCompany(int compId, Company model)
        {
            return await _repo.UpdateMyCompany(compId, model);
        }
    }
}
