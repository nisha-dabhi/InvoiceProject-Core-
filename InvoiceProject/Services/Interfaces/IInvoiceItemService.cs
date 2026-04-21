using InvoiceProject.Models;

namespace InvoiceProject.Services.Interfaces
{
    public interface IInvoiceItemService
    {
        Task<List<InvoiceItem>> GetAll();
        Task<List<InvoiceItem>> GetByInvoiceId(int id);
        Task<List<InvoiceItem>> Create(List<InvoiceItem> model);
        Task<InvoiceItem> Update(int id, InvoiceItem model);
        Task<bool> Delete(int id);
    }
}
