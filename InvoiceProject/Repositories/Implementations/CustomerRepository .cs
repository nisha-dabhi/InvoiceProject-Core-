using InvoiceProject.Data;
using InvoiceProject.Models;
using InvoiceProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Repositories.Implementations
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _context;

        public CustomerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Customer>> GetCustomers()
        {
            return await _context.Customers
                .Include(c => c.Company) 
                .ToListAsync();
        }

        public Customer AddCustomer(Customer customer)
        {
            if (customer.CompId != null)
            {
                var company = _context.Companies.Find(customer.CompId);
                if (company != null)
                    customer.CompanyName = company.CompanyName;
            }

            _context.Customers.Add(customer);
            _context.SaveChanges();

            return customer;
        }

        public Customer UpdateCustomer(int id, Customer customer)
        {
            var existing = _context.Customers.Find(id);
            if (existing == null) return null;

            if (customer.CompId != null)
            {
                var company = _context.Companies.Find(customer.CompId);
                if (company != null)
                    customer.CompanyName = company.CompanyName;
            }

            _context.Entry(existing).CurrentValues.SetValues(customer);
            _context.SaveChanges();

            return existing;
        }

        public Customer GetById(int id)
        {
            return _context.Customers
                .Include(c => c.Company) 
                .FirstOrDefault(i => i.Id == id);
        }

        public bool DeleteCustomer(int id)
        {
            var customer = _context.Customers.Find(id);
            if (customer == null) return false;

            _context.Customers.Remove(customer);
            _context.SaveChanges();

            return true;
        }
    }
}
