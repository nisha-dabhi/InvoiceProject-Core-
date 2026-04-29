using Common.RequestDTO;
using Common.ResponseDTO;
using Interfaces.Repositories;
using Interfaces.Services;


namespace Business.Service
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repo;

        public CustomerService(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<CustomerResponseDTO>> GetCustomers()
        {
            return await _repo.GetCustomers();
        }

        public CustomerRequestDTO AddCustomer(CustomerRequestDTO customer)
        { 
            return _repo.AddCustomer(customer);
        }

        public CustomerRequestDTO UpdateCustomer(int id, CustomerRequestDTO customer)
        {
            return _repo.UpdateCustomer(id, customer);
        }

        public CustomerResponseDTO GetById(int id)
        {
            return _repo.GetById(id);
        }

        public bool DeleteCustomer(int id)
        {
            return _repo.DeleteCustomer(id);
        }
    }
}
