using InvoiceProject.DTO;
using InvoiceProject.Models;

namespace InvoiceProject.Services.Interfaces
{
    public interface IUserService
    {
        Task<object> Login(LoginRequestDTO model);
        Task<object> Register(RegisterDTO model);

        Task<List<User>> GetUsers();
        Task<User> GetById(int id);
        Task<object> AddUser(UserRequestDTO model);
        Task<User> UpdateUser(int id, UserRequestDTO model);
        Task<bool> DeleteUser(int id);

        Task<User> GetLoggedInUser(int userId);
        Task<User> UpdateLoggedInUser(int userId, UserRequestDTO model);
    }
}
