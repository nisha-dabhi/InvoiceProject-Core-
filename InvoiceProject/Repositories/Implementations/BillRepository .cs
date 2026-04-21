using InvoiceProject.Data;
using InvoiceProject.Models;
using InvoiceProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Repositories.Implementations
{
    public class BillRepository : IBillRepository
    {
        private readonly ApplicationDbContext _context;

        public BillRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Bill>> GetAll()
        {
            return await _context.Bills
                .Include(b => b.Customer)
                .Include(b => b.Company)
                .Include(b => b.Product)
                .ToListAsync();
        }

        public async Task<Bill> GetById(int id)
        {
            return await _context.Bills
                .Include(b => b.Customer)
                .Include(b => b.Company)
                .Include(b => b.Product)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<List<Bill>> GetByCustomerId(int customerId)
        {
            return await _context.Bills
                .Include(b => b.Customer)
                .Include(b => b.Company)
                .Include(b => b.Product)
                .Where(b => b.CustoId == customerId)
                .ToListAsync();
        }

        public async Task<Bill> Create(Bill model)
        {
            await _context.Bills.AddAsync(model);
            await _context.SaveChangesAsync();

            return await _context.Bills
                .Include(b => b.Customer)
                .Include(b => b.Company)
                .Include(b => b.Product)
                .FirstOrDefaultAsync(b => b.Id == model.Id);
        }

        public async Task<List<Bill>> CreateBulk(List<Bill> models)
        {
            await _context.Bills.AddRangeAsync(models);
            await _context.SaveChangesAsync();
            return models;
        }

        public async Task<Bill> Update(int id, Bill model)
        {
            if (id != model.Id)
                return null;

            var data = await _context.Bills.FindAsync(id);
            if (data == null)
                return null;

            _context.Entry(data).CurrentValues.SetValues(model);
            await _context.SaveChangesAsync();

            return await _context.Bills
                .Include(b => b.Customer)
                .Include(b => b.Company)
                .Include(b => b.Product)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<bool> Delete(int id)
        {
            var data = await _context.Bills.FindAsync(id);
            if (data == null)
                return false;

            _context.Bills.Remove(data);
            await _context.SaveChangesAsync();
            return true;
        }

        public List<Bill> GetByInvoiceNo(string invoiceNo)
        {
            return _context.Bills
                .Where(x => x.InvoiceNo == invoiceNo)
                .ToList();
        }
    }
}
