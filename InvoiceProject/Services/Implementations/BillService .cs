using InvoiceProject.Models;
using InvoiceProject.Repositories.Interfaces;
using InvoiceProject.Services.Interfaces;

namespace InvoiceProject.Services.Implementations
{
    public class BillService : IBillService
    {
        private readonly IBillRepository _repo;

        public BillService(IBillRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Bill>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<Bill> GetById(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task<List<Bill>> GetByCustomerId(int customerId)
        {
            return await _repo.GetByCustomerId(customerId);
        }

        public async Task<Bill> Create(Bill model)
        {
            return await _repo.Create(model);
        }

        public async Task<List<Bill>> CreateBulk(List<Bill> models)
        {
            return await _repo.CreateBulk(models);
        }

        public async Task<Bill> Update(int id, Bill model)
        {
            return await _repo.Update(id, model);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repo.Delete(id);
        }

        public List<Bill> GetByInvoiceNo(string invoiceNo)
        {
            return _repo.GetByInvoiceNo(invoiceNo);
        }
    }
}
