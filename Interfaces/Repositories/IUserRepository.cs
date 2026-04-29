using Common.DTO;
using Common.RequestDTO;
using Common.ResponseDTO;

namespace Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<UserResponseDTO> GetByEmail(string email);
        Task<List<UserResponseDTO>> GetUsers();
        Task<UserResponseDTO> GetById(int id);
        Task AddUser(UserRequestDTO user);
        Task DeleteUser(int id);
        Task Save();
        Task<bool> EmailExists(string email);
        Task<int> AddCompany(CompanyRequestDTO company);
    }
}