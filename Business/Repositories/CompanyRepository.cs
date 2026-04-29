using Database.Data;
using Database.Models;
using Interfaces.Repositories;
using Common.RequestDTO;
using Common.ResponseDTO;
using Microsoft.EntityFrameworkCore;

namespace Business.Repositories
{
    public class CompanyRepository : ICompanyRepository
    {
        private readonly ApplicationDbContext _context;

        public CompanyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<CompanyResponseDTO>> GetCompanies(int compId)
        {
            var data = await _context.Companies
                .Where(c => c.Id == compId)
                .ToListAsync();
            return data.Select(MapToResponse).ToList();
        }

        public async Task<CompanyResponseDTO> GetMyCompany(int compId)
        {
            var data = await _context.Companies
                .FirstOrDefaultAsync(c => c.Id == compId);
            if (data == null) return null;
            return MapToResponse(data);
        }

        public async Task<CompanyRequestDTO> UpdateMyCompany(int compId, CompanyRequestDTO model)
        {
            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.Id == compId);
            if (company == null) return null;
            company.CompanyName = model.CompanyName;
            company.Phone = model.Phone;
            company.Email = model.Email;
            company.Address = model.Address;
            await _context.SaveChangesAsync();
            return MapToRequest(company);
        }

        private Company MapToEntity(CompanyRequestDTO dto)
        {
            return new Company
            {
                CompanyName = dto.CompanyName,
                Phone = dto.Phone,
                Email = dto.Email,
                Address = dto.Address
            };
        }

        private CompanyResponseDTO MapToResponse(Company entity)
        {
            return new CompanyResponseDTO
            {
                Id = entity.Id,
                CompanyName = entity.CompanyName,
                Phone = entity.Phone,
                Email = entity.Email,
                Address = entity.Address
            };
        }

        private CompanyRequestDTO MapToRequest(Company entity)
        {
            return new CompanyRequestDTO
            {
                CompanyName = entity.CompanyName,
                Phone = entity.Phone,
                Email = entity.Email,
                Address = entity.Address
            };
        }
    }
}