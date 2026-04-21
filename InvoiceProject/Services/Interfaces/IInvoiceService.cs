using InvoiceProject.Models;

namespace InvoiceProject.Services.Interfaces
{
    public interface IInvoiceService
    {
        Task<List<Invoice>> GetAll();
        Task<Invoice> GetById(int id);
        Task<Invoice> Add(Invoice item);
        Task<Invoice> Update(int id, Invoice item);
        Task<bool> Delete(int id);
    }
}
