using Common.RequestDTO;
using Common.ResponseDTO;

namespace Interfaces.Services
{
    public interface IProductService
    {
        Task<List<ProductResponseDTO>> GetProducts();
        ProductRequestDTO AddProduct(ProductRequestDTO product);
        ProductRequestDTO UpdateProduct(int id, ProductRequestDTO product);
        ProductResponseDTO GetById(int id);
        bool DeleteProduct(int id);
    }
}