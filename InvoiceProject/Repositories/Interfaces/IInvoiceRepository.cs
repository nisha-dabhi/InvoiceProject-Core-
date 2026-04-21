using InvoiceProject.Models;

namespace InvoiceProject.Repositories.Interfaces
{
    public interface IInvoiceRepository
    {
        Task<List<Invoice>> GetAll();
        Task<Invoice> GetById(int id);
        Task Add(Invoice item);
        Task Update(int id, Invoice item);
        Task Delete(int id);
        Task Save();
    }
}
