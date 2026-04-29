using Database.Data;
using Database.Models;
using Interfaces.Repositories;
using Common.RequestDTO;
using Common.ResponseDTO;
using Microsoft.EntityFrameworkCore;

namespace Business.Repositories
{
    public class InvoiceItemRepository : IInvoiceItemRepository
    {
        private readonly ApplicationDbContext _context;

        public InvoiceItemRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<InvoiceItemResponseDTO>> GetAll()
        {
            var data = await _context.InvoicesItems.ToListAsync();
            return data.Select(MapToResponse).ToList();
        }

        public async Task<List<InvoiceItemResponseDTO>> GetByInvoiceId(int id)
        {
            var data = await _context.InvoicesItems
                .Include(i => i.Company)
                .Include(i => i.Client)
                .Include(i => i.Invoice)
                .Where(i => i.InvoiceId == id)
                .ToListAsync();
            return data.Select(MapToResponse).ToList();
        }

        public async Task<List<InvoiceItemRequestDTO>> Create(List<InvoiceItemRequestDTO> model)
        {
            var entities = model.Select(MapToEntity).ToList();
            await _context.InvoicesItems.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
            return entities.Select(MapToRequest).ToList();
        }

        public async Task<InvoiceItemRequestDTO> Update(int id, InvoiceItemRequestDTO model)
        {
            var data = await _context.InvoicesItems.FindAsync(id);
            if (data == null) return null;
            var entity = MapToEntity(model);
            entity.Id = id;
            _context.Entry(data).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
            return MapToRequest(data);
        }

        public async Task<bool> Delete(int id)
        {
            var data = await _context.InvoicesItems.FindAsync(id);
            if (data == null) return false;
            _context.InvoicesItems.Remove(data);
            await _context.SaveChangesAsync();
            return true;
        }

        private InvoiceItem MapToEntity(InvoiceItemRequestDTO dto)
        {
            return new InvoiceItem
            {
                InvoiceId = dto.InvoiceId,
                InvoiceNo = dto.InvoiceNo,
                CompId = dto.CompId,
                ClientId = dto.ClientId,
                ProdId = dto.ProdId,
                ProductName = dto.ProductName,
                Quantity = dto.Quantity,
                Price = dto.Price,
                Disc = dto.Disc,
                Tax = dto.Tax,
                Amount = dto.Amount
            };
        }

        private InvoiceItemResponseDTO MapToResponse(InvoiceItem entity)
        {
            return new InvoiceItemResponseDTO
            {
                Id = entity.Id,
                InvoiceId = entity.InvoiceId,
                InvoiceNo = entity.InvoiceNo,
                CompId = entity.CompId,
                ClientId = entity.ClientId,
                ProdId = entity.ProdId,
                ProductName = entity.ProductName,
                Quantity = entity.Quantity,
                Price = entity.Price,
                Disc = entity.Disc,
                Tax = entity.Tax,
                Amount = entity.Amount,

                Date = entity.Invoice?.Date,
                DueDate = entity.Invoice?.DueDate,

                CompanyName =entity.Company?.CompanyName,
                CompanyPhone = entity.Company?.Phone,
                CompanyEmail = entity.Company?.Email,
                CompanyAddress = entity.Company?.Address,

                ClientBillTo = entity.Client?.BillTo,
                ClientPhone = entity.Client?.Phone,
                ClientEmail = entity.Client?.Email,
                ClientAddress = entity.Client?.Address
            };
        }

        private InvoiceItemRequestDTO MapToRequest(InvoiceItem entity)
        {
            return new InvoiceItemRequestDTO
            {
                InvoiceId = entity.InvoiceId,
                InvoiceNo = entity.InvoiceNo,
                CompId = entity.CompId,
                ClientId = entity.ClientId,
                ProdId = entity.ProdId,
                ProductName = entity.ProductName,
                Quantity = entity.Quantity,
                Price = entity.Price,
                Disc = entity.Disc,
                Tax = entity.Tax,
                Amount = entity.Amount
            };
        }
    }
}