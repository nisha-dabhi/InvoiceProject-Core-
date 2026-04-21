using InvoiceProject.Models;
using InvoiceProject.Repositories.Interfaces;
using InvoiceProject.Services.Interfaces;

namespace InvoiceProject.Services.Implementations
{
    public class InvoiceService : IInvoiceService
    {
        private readonly IInvoiceRepository _repo;

        public InvoiceService(IInvoiceRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Invoice>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<Invoice> GetById(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task<Invoice> Add(Invoice item)
        {
            await _repo.Add(item);
            await _repo.Save();
            return item;
        }

        public async Task<Invoice> Update(int id, Invoice item)
        {
            await _repo.Update(id, item);
            await _repo.Save();

            return await _repo.GetById(id);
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
