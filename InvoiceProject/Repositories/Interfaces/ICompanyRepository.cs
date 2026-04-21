using InvoiceProject.Models;

namespace InvoiceProject.Repositories.Interfaces
{
    public interface ICompanyRepository
    {
        Task<List<Company>> GetCompanies(int compId);
        Task<Company> GetMyCompany(int compId);
        Task<Company> UpdateMyCompany(int compId, Company model);
    }
}
