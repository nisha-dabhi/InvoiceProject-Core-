using Database.Data;
using Database.Models;
using Interfaces.Repositories;
using Common.RequestDTO;
using Common.ResponseDTO;
using Microsoft.EntityFrameworkCore;

namespace Business.Repositories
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

        public async Task<BillInfoResponseDTO> GetById(int id)
        {
            var data = await _context.BillInfos.FindAsync(id);
            if (data == null) return null;
            return MapToResponse(data);
        }
        public async Task<BillInfoResponseDTO> Create(BillInfoRequestDTO model)
        {
            var entity = MapToEntity(model);
            await _context.BillInfos.AddAsync(entity);
            await _context.SaveChangesAsync();
            return MapToResponse(entity);
        }

        public async Task<BillInfoResponseDTO> Update(int id, BillInfoRequestDTO model)
        {
            var data = await _context.BillInfos.FindAsync(id);
            if (data == null) return null;
            var entity = MapToEntity(model);
            entity.Id = id;
            _context.Entry(data).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
            return MapToResponse(data);
        }

        public async Task<bool> Delete(int id)
        {
            var data = await _context.BillInfos.FindAsync(id);
            if (data == null) return false;
            _context.BillInfos.Remove(data);
            await _context.SaveChangesAsync();
            return true;
        }

        private BillInfo MapToEntity(BillInfoRequestDTO dto)
        {
            return new BillInfo
            {
                InvoiceNo = dto.InvoiceNo,
                Date = dto.Date,
                DueDate = dto.DueDate,
                CompanyName = dto.CompanyName,
                ClientName = dto.ClientName,
                Amount = dto.Amount,
                CompId = dto.CompId
            };
        }

        private BillInfoResponseDTO MapToResponse(BillInfo entity)
        {
            return new BillInfoResponseDTO
            {
                Id = entity.Id,
                InvoiceNo = entity.InvoiceNo,
                Date = entity.Date,
                DueDate = entity.DueDate,
                CompanyName = entity.CompanyName,
                ClientName = entity.ClientName,
                Amount = entity.Amount,
                CompId = entity.CompId
            };
        }
    }
}