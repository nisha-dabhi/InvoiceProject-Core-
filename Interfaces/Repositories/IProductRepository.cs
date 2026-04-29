using Common.RequestDTO;
using Common.ResponseDTO;

namespace Interfaces.Repositories
{
    public interface IProductRepository
    {
        Task<List<ProductResponseDTO>> GetProducts();
        ProductRequestDTO AddProduct(ProductRequestDTO product);
        ProductRequestDTO UpdateProduct(int id, ProductRequestDTO product);
        ProductResponseDTO GetById(int id);
        bool DeleteProduct(int id);
    }
}