using Common.DTO;
using Common.ResponseDTO;

namespace Interfaces.Services
{
    public interface IUserService
    {
        Task<object> Login(LoginRequestDTO model);
        Task<object> Register(RegisterDTO model);
        Task<List<UserResponseDTO>> GetUsers();
        Task<UserResponseDTO> GetById(int id);
        Task<object> AddUser(UserRequestDTO model);
        Task<UserResponseDTO> UpdateUser(int id, UserRequestDTO model);
        Task<bool> DeleteUser(int id);
        Task<UserResponseDTO> GetLoggedInUser(int userId);
        Task<UserResponseDTO> UpdateLoggedInUser(int userId, UserRequestDTO model);
    }
}