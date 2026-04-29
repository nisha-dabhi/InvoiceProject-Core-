using Common.RequestDTO;
using Common.ResponseDTO;
using Database.Data;
using Database.Models;
using Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Business.Repositories
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly ApplicationDbContext _context;

        public InvoiceRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<InvoiceResponseDTO>> GetAll()
        {
            var data = await _context.Invoices
                .Include(i => i.Company)
                .ToListAsync();
            return data.Select(MapToResponse).ToList();
        }

        public async Task<InvoiceResponseDTO> GetById(int id)
        {
            var data = await _context.Invoices
                .Include(i => i.Company)
                .FirstOrDefaultAsync(i => i.Id == id);
            if (data == null) return null;
            return MapToResponse(data);
        }

        public async Task Add(InvoiceRequestDTO item)
        {
            var entity = MapToEntity(item);
            await _context.Invoices.AddAsync(entity);
        }

        public async Task Update(int id, InvoiceRequestDTO item)
        {
            var existing = await _context.Invoices.FindAsync(id);
            if (existing == null) return;
            var entity = MapToEntity(item);
            entity.Id = id;
            _context.Entry(existing).CurrentValues.SetValues(entity);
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

        private Invoice MapToEntity(InvoiceRequestDTO dto)
        {
            return new Invoice
            {
                InvoiceNo = dto.InvoiceNo,
                Date = dto.Date,
                DueDate = dto.DueDate,
                TotalAmount = dto.TotalAmount,
                ClientId = dto.ClientId,
                CompId = dto.CompId
            };
        }

        private InvoiceResponseDTO MapToResponse(Invoice entity)
        {
            return new InvoiceResponseDTO
            {
                Id = entity.Id,
                InvoiceNo = entity.InvoiceNo,
                Date = entity.Date,
                DueDate = entity.DueDate,
                TotalAmount = entity.TotalAmount,
                ClientId = entity.ClientId,
                CompId = entity.CompId                     
            };
        }
    }
}