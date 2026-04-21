using InvoiceProject.Models;
using System.Diagnostics;

namespace InvoiceProject.Repositories.Interfaces
{
    public interface IProductRepository
    {
        Task<List<Product>> GetProducts();
        Product AddProduct(Product product);
        Product UpdateProduct(int id, Product product);
        Product GetById(int id);
    bool DeleteProduct(int id);
    }
}
