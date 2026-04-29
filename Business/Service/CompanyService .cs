using Common.RequestDTO;
using Common.ResponseDTO;
using Database.Models;
using Interfaces.Repositories;
using Interfaces.Services;

namespace Business.Service
{
    public class CompanyService : ICompanyService
    {
        private readonly ICompanyRepository _repo;

        public CompanyService(ICompanyRepository repo)
        {
            _repo = repo;
        }
        
        public async Task<List<CompanyResponseDTO>> GetCompanies(int compId)
        {
            return await _repo.GetCompanies(compId);
        }

        public async Task<CompanyResponseDTO> GetMyCompany(int compId)
        {
            return await _repo.GetMyCompany(compId);
        }

        public async Task<CompanyRequestDTO> UpdateMyCompany(int compId, CompanyRequestDTO model)
        {
            return await _repo.UpdateMyCompany(compId, model);
        }
    }
}
