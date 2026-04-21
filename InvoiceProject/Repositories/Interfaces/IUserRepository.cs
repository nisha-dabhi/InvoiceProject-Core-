using InvoiceProject.Models;

namespace InvoiceProject.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User> GetByEmail(string email);
        Task<List<User>> GetUsers();
        Task<User> GetById(int id);
        Task AddUser(User user);
        Task DeleteUser(User user);
        Task Save();

        Task<bool> EmailExists(string email);
        Task AddCompany(Company company);
    }
}
