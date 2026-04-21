using InvoiceProject.Data;
using InvoiceProject.Models;
using InvoiceProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Repositories.Implementations
{
    public class InvoiceItemRepository : IInvoiceItemRepository
    {
        private readonly ApplicationDbContext _context;

        public InvoiceItemRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<InvoiceItem>> GetAll()
        {
            return await _context.InvoicesItems.ToListAsync();
        }

        public async Task<List<InvoiceItem>> GetByInvoiceId(int id)
        {
            return await _context.InvoicesItems
                .Include(i => i.Company)
                .Include(i => i.Client)
                .Include(i => i.Invoice)
                .Where(i => i.InvoiceId == id)
                .ToListAsync();
        }

        public async Task<List<InvoiceItem>> Create(List<InvoiceItem> model)
        {
            await _context.InvoicesItems.AddRangeAsync(model);
            await _context.SaveChangesAsync();
            return model;
        }

        public async Task<InvoiceItem> Update(int id, InvoiceItem model)
        {
            if (id != model.Id)
                return null;

            var data = await _context.InvoicesItems.FindAsync(id);
            if (data == null)
                return null;

            _context.Entry(data).CurrentValues.SetValues(model);
            await _context.SaveChangesAsync();

            return data;
        }

        public async Task<bool> Delete(int id)
        {
            var data = await _context.InvoicesItems.FindAsync(id);
            if (data == null)
                return false;

            _context.InvoicesItems.Remove(data);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
