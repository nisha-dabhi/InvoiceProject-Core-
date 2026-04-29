using Database.Data;
using Database.Models;
using Interfaces.Repositories;
using Common.DTO;
using Common.ResponseDTO;
using Microsoft.EntityFrameworkCore;

namespace Business.Repositories
{
    public class BillRepository : IBillRepository
    {
        private readonly ApplicationDbContext _context;

        public BillRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<BillResponseDTO>> GetAll()
        {
            var data = await _context.Bills
                .Include(b => b.Customer)
                .Include(b => b.Company)
                .Include(b => b.Product)
                .ToListAsync();
            return data.Select(MapToResponse).ToList();
        }

        public async Task<BillResponseDTO> GetById(int id)
        {
            var data = await _context.Bills
                .Include(b => b.Customer)
                .Include(b => b.Company)
                .Include(b => b.Product)
                .FirstOrDefaultAsync(b => b.Id == id);
            if (data == null) return null;
            return MapToResponse(data);
        }

        public async Task<List<BillResponseDTO>> GetByCustomerId(int customerId)
        {
            var data = await _context.Bills
                .Include(b => b.Customer)
                .Include(b => b.Company)
                .Include(b => b.Product)
                .Where(b => b.CustoId == customerId)
                .ToListAsync();
            return data.Select(MapToResponse).ToList();
        }

        public async Task<BillRequestDTO> Create(BillRequestDTO model)
        {
            var entity = MapToEntity(model);
            await _context.Bills.AddAsync(entity);
            await _context.SaveChangesAsync();
            var created = await _context.Bills
                .Include(b => b.Customer)
                .Include(b => b.Company)
                .Include(b => b.Product)
                .FirstOrDefaultAsync(b => b.Id == entity.Id);
            return MapToRequest(created);
        }

        public async Task<List<BillRequestDTO>> CreateBulk(List<BillRequestDTO> models)
        {
            var entities = models.Select(MapToEntity).ToList();
            await _context.Bills.AddRangeAsync(entities);
            await _context.SaveChangesAsync();
            return entities.Select(MapToRequest).ToList();
        }

        public async Task<BillRequestDTO> Update(int id, BillRequestDTO model)
        {
            var data = await _context.Bills.FindAsync(id);
            if (data == null) return null;
            var entity = MapToEntity(model);
            entity.Id = id;
            _context.Entry(data).CurrentValues.SetValues(entity);
            await _context.SaveChangesAsync();
            var updated = await _context.Bills
                .Include(b => b.Customer)
                .Include(b => b.Company)
                .Include(b => b.Product)
                .FirstOrDefaultAsync(b => b.Id == id);
            return MapToRequest(updated);
        }

        public async Task<bool> Delete(int id)
        {
            var data = await _context.Bills.FindAsync(id);
            if (data == null) return false;
            _context.Bills.Remove(data);
            await _context.SaveChangesAsync();
            return true;
        }

        public List<BillResponseDTO> GetByInvoiceNo(string invoiceNo)
        {
            return _context.Bills
                .Where(x => x.InvoiceNo == invoiceNo)
                .ToList()
                .Select(MapToResponse)
                .ToList();
        }

        private Bill MapToEntity(BillRequestDTO dto)
        {
            return new Bill
            {
                Date = dto.Date,
                DueDate = dto.DueDate,
                CustomerName = dto.CustomerName,
                InvoiceNo = dto.InvoiceNo,
                CompanyName = dto.CompanyName,
                ProductName = dto.ProductName,
                Quantity = dto.Quantity,
                Price = dto.Price,
                Disc = dto.Disc,
                Tax = dto.Tax,
                Amount = dto.Amount,
                CompId = dto.CompId,
                CustoId = dto.CustoId,
                ProdId = dto.ProdId
            };
        }

        private BillResponseDTO MapToResponse(Bill entity)
        {
            return new BillResponseDTO
            {
                Id = entity.Id,
                Date = entity.Date,
                DueDate = entity.DueDate,
                CustomerName = entity.CustomerName,
                InvoiceNo = entity.InvoiceNo,
                CompanyName = entity.CompanyName,
                ProductName = entity.ProductName,
                Quantity = entity.Quantity,
                Price = entity.Price,
                Disc = entity.Disc,
                Tax = entity.Tax,
                Amount = entity.Amount,
                CompId = entity.CompId,
                CustoId = entity.CustoId,
                ProdId = entity.ProdId,

                CompanyPhone = entity.Company?.Phone,
                CompanyEmail = entity.Company?.Email,
                CompanyAddress = entity.Company?.Address,

                CustomerBillTo = entity.Customer?.BillTo,
                CustomerPhone = entity.Customer?.Phone,
                CustomerEmail = entity.Customer?.Email,
                CustomerAddress = entity.Customer?.Address
            };
        }

        private BillRequestDTO MapToRequest(Bill entity)
        {
            return new BillRequestDTO
            {
                Date = entity.Date,
                DueDate = entity.DueDate,
                CustomerName = entity.CustomerName,
                InvoiceNo = entity.InvoiceNo,
                CompanyName = entity.CompanyName,
                ProductName = entity.ProductName,
                Quantity = entity.Quantity,
                Price = entity.Price,
                Disc = entity.Disc,
                Tax = entity.Tax,
                Amount = entity.Amount,
                CompId = entity.CompId,
                CustoId = entity.CustoId,
                ProdId = entity.ProdId
            };
        }
    }
}