using Common.RequestDTO;
using Common.ResponseDTO;

namespace Interfaces.Repositories
{
    public interface ICustomerRepository
    {
        Task<List<CustomerResponseDTO>> GetCustomers();
        CustomerRequestDTO AddCustomer(CustomerRequestDTO customer);
        CustomerRequestDTO UpdateCustomer(int id, CustomerRequestDTO customer);
        CustomerResponseDTO GetById(int id);
        bool DeleteCustomer(int id);
    }
}
