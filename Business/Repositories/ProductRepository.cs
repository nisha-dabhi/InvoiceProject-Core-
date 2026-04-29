using Database.Data;
using Database.Models;
using Interfaces.Repositories;
using Common.RequestDTO;
using Common.ResponseDTO;
using Microsoft.EntityFrameworkCore;

namespace Business.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ProductResponseDTO>> GetProducts()
        {
            var data = await _context.Products.ToListAsync();
            return data.Select(MapToResponse).ToList();
        }

        public ProductRequestDTO AddProduct(ProductRequestDTO product)
        {
            var entity = MapToEntity(product);
            _context.Products.Add(entity);
            _context.SaveChanges();
            return MapToRequest(entity);
        }

        public ProductRequestDTO UpdateProduct(int id, ProductRequestDTO product)
        {
            var existing = _context.Products.Find(id);
            if (existing == null) return null;
            var entity = MapToEntity(product);
            entity.Id = id;
            _context.Entry(existing).CurrentValues.SetValues(entity);
            _context.SaveChanges();
            return MapToRequest(existing);
        }

        public ProductResponseDTO GetById(int id)
        {
            var data = _context.Products.FirstOrDefault(i => i.Id == id);
            if (data == null) return null;
            return MapToResponse(data);
        }

        public bool DeleteProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return false;
            _context.Products.Remove(product);
            _context.SaveChanges();
            return true;
        }

        private Product MapToEntity(ProductRequestDTO dto)
        {
            return new Product
            {
                ProductName = dto.ProductName,
                Description = dto.Description,
                Category = dto.Category,
                Stock = dto.Stock,
                Status = dto.Status,
                Price = dto.Price,
                CompId = dto.CompId
            };
        }

        private ProductResponseDTO MapToResponse(Product entity)
        {
            return new ProductResponseDTO
            {
                Id = entity.Id,
                ProductName = entity.ProductName,
                Description = entity.Description,
                Category = entity.Category,
                Stock = entity.Stock,
                Status = entity.Status,
                Price = entity.Price,
                CompId = entity.CompId
            };
        }

        private ProductRequestDTO MapToRequest(Product entity)
        {
            return new ProductRequestDTO
            {
                ProductName = entity.ProductName,
                Description = entity.Description,
                Category = entity.Category,
                Stock = entity.Stock,
                Status = entity.Status,
                Price = entity.Price,
                CompId = entity.CompId
            };
        }
    }
}