using InvoiceProject.Models;
using InvoiceProject.Repositories.Interfaces;
using InvoiceProject.Services.Interfaces;

namespace InvoiceProject.Services.Implementations
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Product>> GetProducts()
        {
            return await _repo.GetProducts();
        }

        public Product AddProduct(Product product)
        {
            return _repo.AddProduct(product);
        }

        public Product UpdateProduct(int id, Product product)
        {
            return _repo.UpdateProduct(id, product);
        }

        public Product GetById(int id)
        {
            return _repo.GetById(id);
        }

        public bool DeleteProduct(int id)
        {
            return _repo.DeleteProduct(id);
        }
    }
}
