using Common.DTO;
using Common.RequestDTO;
using Common.ResponseDTO;
using Database.Data;
using Database.Models;
using Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Business.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserResponseDTO> GetByEmail(string email)
        {
            var data = await _context.Users
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(u => u.Email == email);
            if (data == null) return null;
            return MapToResponse(data);
        }

        public async Task<List<UserResponseDTO>> GetUsers()
        {
            var data = await _context.Users.ToListAsync();
            return data.Select(MapToResponse).ToList();
        }

        public async Task<UserResponseDTO> GetById(int id)
        {
            var data = await _context.Users.FirstOrDefaultAsync(i => i.Id == id);
            if (data == null) return null;
            return MapToResponse(data);
        }

        public async Task AddUser(UserRequestDTO dto)
        {
            var entity = MapToEntity(dto);
            _context.Users.Add(entity);
        }

        public async Task DeleteUser(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return;
            _context.Users.Remove(user);
        }

        public async Task<bool> EmailExists(string email)
        {
            return _context.Users
                .IgnoreQueryFilters()
                .Any(u => u.Email.ToLower() == email);
        }

        //public async Task AddCompany(CompanyRequestDTO dto)
        //{
        //    var entity = new Company
        //    {
        //        CompanyName = dto.CompanyName,
        //        Email = dto.Email,
        //        Phone = dto.Phone,
        //        Address = dto.Address
        //    };
        //    _context.Companies.Add(entity);
        //}
        public async Task<int> AddCompany(CompanyRequestDTO dto)
        {
            var entity = new Company
            {
                CompanyName = dto.CompanyName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address
            };
            _context.Companies.Add(entity);
            await _context.SaveChangesAsync();
            return entity.Id;
        }
        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }

        private User MapToEntity(UserRequestDTO dto)
        {
            return new User
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                PasswordHash = dto.PasswordHash,
                CompId = dto.CompId
            };
        }

        private UserResponseDTO MapToResponse(User entity)
        {
            return new UserResponseDTO
            {
                Id = entity.Id,
                FirstName = entity.FirstName,
                LastName = entity.LastName,
                Email = entity.Email,
                Phone = entity.Phone,
                PasswordHash = entity.PasswordHash,
                CompId = entity.CompId
            };
        }
    }
}