using InvoiceProject.Models;

namespace InvoiceProject.Services.Interfaces
{
    public interface IProductService
    {
        Task<List<Product>> GetProducts();
        Product AddProduct(Product product);
        Product UpdateProduct(int id, Product product);
        Product GetById(int id);
        bool DeleteProduct(int id);
    }
}
