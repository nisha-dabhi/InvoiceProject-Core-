using InvoiceProject.Models;

namespace InvoiceProject.Repositories.Interfaces
{
    public interface ICustomerRepository
    {
        Task<List<Customer>> GetCustomers();
        Customer AddCustomer(Customer customer);
        Customer UpdateCustomer(int id, Customer customer);
        Customer GetById(int id);
        bool DeleteCustomer(int id);
    }
}
