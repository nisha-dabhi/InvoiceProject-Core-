using InvoiceProject.Data;
using InvoiceProject.Models;
using InvoiceProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Repositories.Implementations
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly ApplicationDbContext _context;

        public InvoiceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Invoice>> GetAll()
        {
            return await _context.Invoices
                .Include(i => i.Company) 
                .ToListAsync();
        }

        public async Task<Invoice> GetById(int id)
        {
            return await _context.Invoices
                .Include(i => i.Company) 
                .FirstOrDefaultAsync(i => i.Id == id);
        }

        public async Task Add(Invoice item)
        {
            await _context.Invoices.AddAsync(item);
        }

        public async Task Update(int id, Invoice item)
        {
            var existing = await _context.Invoices.FindAsync(id);
            if (existing == null) return;

            _context.Entry(existing).CurrentValues.SetValues(item);
        }

        public async Task Delete(int id)
        {
            var item = await _context.Invoices.FindAsync(id);
            if (item == null) return;

            _context.Invoices.Remove(item);
        }

        public async Task Save()
        {
            await _context.SaveChangesAsync();
        }
    }
}
