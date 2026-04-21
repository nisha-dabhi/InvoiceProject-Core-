using InvoiceProject.Models;

namespace InvoiceProject.Repositories.Interfaces
{
    public interface IInvoiceItemRepository
    {
        Task<List<InvoiceItem>> GetAll();
        Task<List<InvoiceItem>> GetByInvoiceId(int id);
        Task<List<InvoiceItem>> Create(List<InvoiceItem> model);
        Task<InvoiceItem> Update(int id, InvoiceItem model);
        Task<bool> Delete(int id);
    }
}
