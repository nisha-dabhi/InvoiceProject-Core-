using Database.Data;
using Database.Models;
using Interfaces.Repositories;
using Common.RequestDTO;
using Common.ResponseDTO;
using Microsoft.EntityFrameworkCore;

namespace Business.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly ApplicationDbContext _context;

        public CustomerRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<CustomerResponseDTO>> GetCustomers()
        {
            var data = await _context.Customers
                .Include(c => c.Company)
                .ToListAsync();
            return data.Select(MapToResponse).ToList();
        }

        public CustomerRequestDTO AddCustomer(CustomerRequestDTO customer)
        {
            var entity = MapToEntity(customer);
            if (entity.CompId != null)
            {
                var company = _context.Companies.Find(entity.CompId);
                if (company != null)
                    entity.CompanyName = company.CompanyName;
            }
            _context.Customers.Add(entity);
            _context.SaveChanges();
            return MapToRequest(entity);
        }

        public CustomerRequestDTO UpdateCustomer(int id, CustomerRequestDTO customer)
        {
            var existing = _context.Customers.Find(id);
            if (existing == null) return null;
            var entity = MapToEntity(customer);
            entity.Id = id;
            if (entity.CompId != null)
            {
                var company = _context.Companies.Find(entity.CompId);
                if (company != null)
                    entity.CompanyName = company.CompanyName;
            }
            _context.Entry(existing).CurrentValues.SetValues(entity);
            _context.SaveChanges();
            return MapToRequest(existing);
        }

        public CustomerResponseDTO GetById(int id)
        {
            var data = _context.Customers
                .Include(c => c.Company)
                .FirstOrDefault(i => i.Id == id);
            if (data == null) return null;
            return MapToResponse(data);
        }

        public bool DeleteCustomer(int id)
        {
            var customer = _context.Customers.Find(id);
            if (customer == null) return false;
            _context.Customers.Remove(customer);
            _context.SaveChanges();
            return true;
        }

        private Customer MapToEntity(CustomerRequestDTO dto)
        {
            return new Customer
            {
                CustomerName = dto.CustomerName,
                BillTo = dto.BillTo,
                Phone = dto.Phone,
                Email = dto.Email,
                Address = dto.Address,
                CompanyName = dto.CompanyName,
                CompId = dto.CompId
            };
        }

        private CustomerResponseDTO MapToResponse(Customer entity)
        {
            return new CustomerResponseDTO
            {
                Id = entity.Id,
                CustomerName = entity.CustomerName,
                BillTo = entity.BillTo,
                Phone = entity.Phone,
                Email = entity.Email,
                Address = entity.Address,
                CompanyName = entity.CompanyName,
                CompId = entity.CompId
            };
        }

        private CustomerRequestDTO MapToRequest(Customer entity)
        {
            return new CustomerRequestDTO
            {
                CustomerName = entity.CustomerName,
                BillTo = entity.BillTo,
                Phone = entity.Phone,
                Email = entity.Email,
                Address = entity.Address,
                CompanyName = entity.CompanyName,
                CompId = entity.CompId
            };
        }
    }
}