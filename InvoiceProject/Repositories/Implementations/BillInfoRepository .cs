using InvoiceProject.Data;
using InvoiceProject.Models;
using InvoiceProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Repositories.Implementations
{
    public class BillInfoRepository : IBillInfoRepository
    {
        private readonly ApplicationDbContext _context;

        public BillInfoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<object>> GetAllInfo()
        {
            return await _context.BillInfos
                .GroupBy(b => new { b.InvoiceNo, b.Date, b.DueDate, b.CompanyName, b.ClientName })
                .Select(g => new
                {
                    id = g.Min(b => b.Id),
                    invoiceNo = g.Key.InvoiceNo,
                    date = g.Key.Date,
                    dueDate = g.Key.DueDate,
                    companyName = g.Key.CompanyName,
                    clientName = g.Key.ClientName,
                    amount = g.Sum(b => b.Amount)
                })
                .OrderBy(b => b.invoiceNo)
                .ToListAsync<object>();
        }

        public async Task<BillInfo> GetById(int id)
        {
            return await _context.BillInfos.FindAsync(id);
        }

        public async Task<BillInfo> Create(BillInfo model)
        {
            await _context.BillInfos.AddAsync(model);
            await _context.SaveChangesAsync();
            return model;
        }

        public async Task<BillInfo> Update(int id, BillInfo model)
        {
            if (id != model.Id)
                return null;

            var data = await _context.BillInfos.FindAsync(id);
            if (data == null)
                return null;

            _context.Entry(data).CurrentValues.SetValues(model);
            await _context.SaveChangesAsync();

            return data;
        }

        public async Task<bool> Delete(int id)
        {
            var data = await _context.BillInfos.FindAsync(id);
            if (data == null)
                return false;

            _context.BillInfos.Remove(data);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
