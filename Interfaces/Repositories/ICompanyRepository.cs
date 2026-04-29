using Common.RequestDTO;
using Common.ResponseDTO;

namespace Interfaces.Repositories
{
    public interface ICompanyRepository
    {
        Task<List<CompanyResponseDTO>> GetCompanies(int compId);
        Task<CompanyResponseDTO> GetMyCompany(int compId);
        Task<CompanyRequestDTO> UpdateMyCompany(int compId, CompanyRequestDTO model);
    }
}
