using InvoiceProject.Models;
using InvoiceProject.Repositories.Interfaces;
using InvoiceProject.Services.Interfaces;

namespace InvoiceProject.Services.Implementations
{
    public class InvoiceItemService : IInvoiceItemService
    {
        private readonly IInvoiceItemRepository _repo;

        public InvoiceItemService(IInvoiceItemRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<InvoiceItem>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<List<InvoiceItem>> GetByInvoiceId(int id)
        {
            return await _repo.GetByInvoiceId(id);
        }

        public async Task<List<InvoiceItem>> Create(List<InvoiceItem> model)
        {
            return await _repo.Create(model);
        }

        public async Task<InvoiceItem> Update(int id, InvoiceItem model)
        {
            return await _repo.Update(id, model);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repo.Delete(id);
        }
    }
}
