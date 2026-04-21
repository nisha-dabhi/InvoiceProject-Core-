using InvoiceProject.Data;
using InvoiceProject.Models;
using InvoiceProject.Repositories.Interfaces;
using InvoiceProject.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Services.Implementations
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repo;

        public CustomerService(ICustomerRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Customer>> GetCustomers()
        {
            return await _repo.GetCustomers();
        }

        public Customer AddCustomer(Customer customer)
        {
            return _repo.AddCustomer(customer);
        }

        public Customer UpdateCustomer(int id, Customer customer)
        {
            return _repo.UpdateCustomer(id, customer);
        }

        public Customer GetById(int id)
        {
            return _repo.GetById(id);
        }

        public bool DeleteCustomer(int id)
        {
            return _repo.DeleteCustomer(id);
        }
    }
}
