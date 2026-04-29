using Common.RequestDTO;
using Common.ResponseDTO;
using Interfaces.Repositories;
using Interfaces.Services;

namespace Business.Service
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _repo;

        public InvoiceService(IInvoiceRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<InvoiceResponseDTO>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<InvoiceResponseDTO> GetById(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task<InvoiceRequestDTO> Add(InvoiceRequestDTO item)
        {
            await _repo.Add(item);
            await _repo.Save();
            return item;
        }

        public async Task<InvoiceRequestDTO> Update(int id, InvoiceRequestDTO item)
        {
            var existing = await _repo.GetById(id);
            if (existing == null) return null;
            await _repo.Update(id, item);
            await _repo.Save();
            return item;
        }

        public async Task<bool> Delete(int id)
        {
            var data = await _repo.GetById(id);
            if (data == null) return false;
            await _repo.Delete(id);
            await _repo.Save();
            return true;
        }
    }
}