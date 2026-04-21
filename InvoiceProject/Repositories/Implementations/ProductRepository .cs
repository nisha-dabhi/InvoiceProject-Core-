using InvoiceProject.Data;
using InvoiceProject.Models;
using InvoiceProject.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace InvoiceProject.Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly ApplicationDbContext _context;

        public ProductRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Product>> GetProducts()
        {
            return await _context.Products.ToListAsync();
        }

        public Product AddProduct(Product product)
        {
            _context.Products.Add(product);
            _context.SaveChanges();
            return product;
        }

        public Product UpdateProduct(int id, Product product)
        {
            var existing = _context.Products.Find(id);
            if (existing == null) return null;

            _context.Entry(existing).CurrentValues.SetValues(product);
            _context.SaveChanges();

            return existing;
        }

        public Product GetById(int id)
        {
            return _context.Products.FirstOrDefault(i => i.Id == id);
        }

        public bool DeleteProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product == null) return false;

            _context.Products.Remove(product);
            _context.SaveChanges();

            return true;
        }
    }
}
