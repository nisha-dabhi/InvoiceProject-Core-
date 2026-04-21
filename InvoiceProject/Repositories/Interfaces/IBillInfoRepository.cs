using InvoiceProject.Models;

namespace InvoiceProject.Repositories.Interfaces
{
    public interface IBillInfoRepository
    {
        Task<List<object>> GetAllInfo();
        Task<BillInfo> GetById(int id);
        Task<BillInfo> Create(BillInfo model);
        Task<BillInfo> Update(int id, BillInfo model);
        Task<bool> Delete(int id);
    }
}
