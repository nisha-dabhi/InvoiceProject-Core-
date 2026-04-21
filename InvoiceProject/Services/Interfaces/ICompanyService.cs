using InvoiceProject.Models;

namespace InvoiceProject.Services.Interfaces
{
    public interface ICompanyService
    {
        Task<List<Company>> GetCompanies(int compId);
        Task<Company> GetMyCompany(int compId);
        Task<Company> UpdateMyCompany(int compId, Company model);
    }
}
