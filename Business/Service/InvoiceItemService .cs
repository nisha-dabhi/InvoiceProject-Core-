using Common.RequestDTO;
using Common.ResponseDTO;
using Interfaces.Repositories;
using Interfaces.Services;

namespace Business.Service
{
    public class InvoiceItemService : IInvoiceItemService
    {
        private readonly IInvoiceItemRepository _repo;

        public InvoiceItemService(IInvoiceItemRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<InvoiceItemResponseDTO>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<List<InvoiceItemResponseDTO>> GetByInvoiceId(int id)
        {
            return await _repo.GetByInvoiceId(id);
        }

        public async Task<List<InvoiceItemRequestDTO>> Create(List<InvoiceItemRequestDTO> model)
        {
            return await _repo.Create(model);
        }

        public async Task<InvoiceItemRequestDTO> Update(int id, InvoiceItemRequestDTO model)
        {
            return await _repo.Update(id, model);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repo.Delete(id);
        }
    }
}