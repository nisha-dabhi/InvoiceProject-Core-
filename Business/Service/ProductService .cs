using Common.RequestDTO;
using Common.ResponseDTO;
using Interfaces.Repositories;
using Interfaces.Services;

namespace Business.Service
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _repo;

        public ProductService(IProductRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<ProductResponseDTO>> GetProducts()
        {
            return await _repo.GetProducts();
        }

        public ProductRequestDTO AddProduct(ProductRequestDTO product)
        {
            return _repo.AddProduct(product);
        }

        public ProductRequestDTO UpdateProduct(int id, ProductRequestDTO product)
        {
            return _repo.UpdateProduct(id, product);
        }

        public ProductResponseDTO GetById(int id)
        {
            return _repo.GetById(id);
        }

        public bool DeleteProduct(int id)
        {
            return _repo.DeleteProduct(id);
        }
    }
}