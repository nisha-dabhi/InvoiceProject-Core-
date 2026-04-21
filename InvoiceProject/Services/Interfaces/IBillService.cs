using InvoiceProject.Models;

namespace InvoiceProject.Services.Interfaces
{
    public interface IBillService
    {
        Task<List<Bill>> GetAll();
        Task<Bill> GetById(int id);
        Task<List<Bill>> GetByCustomerId(int customerId);
        Task<Bill> Create(Bill model);
        Task<List<Bill>> CreateBulk(List<Bill> models);
        Task<Bill> Update(int id, Bill model);
        Task<bool> Delete(int id);
        List<Bill> GetByInvoiceNo(string invoiceNo);
    }
}
