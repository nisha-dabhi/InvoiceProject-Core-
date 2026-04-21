using InvoiceProject.Models;
using InvoiceProject.Repositories.Interfaces;
using InvoiceProject.Services.Interfaces;

namespace InvoiceProject.Services.Implementations
{
    public class BillInfoService : IBillInfoService
    {
        private readonly IBillInfoRepository _repo;

        public BillInfoService(IBillInfoRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<object>> GetAllInfo()
        {
            return await _repo.GetAllInfo();
        }

        public async Task<BillInfo> GetById(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task<BillInfo> Create(BillInfo model)
        {
            return await _repo.Create(model);
        }

        public async Task<BillInfo> Update(int id, BillInfo model)
        {
            return await _repo.Update(id, model);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repo.Delete(id);
        }
    }
}
