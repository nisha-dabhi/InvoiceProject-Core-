using Common.RequestDTO;
using Common.ResponseDTO;

namespace Interfaces.Repositories
{
    public interface IInvoiceItemRepository
    {
        Task<List<InvoiceItemResponseDTO>> GetAll();
        Task<List<InvoiceItemResponseDTO>> GetByInvoiceId(int id);
        Task<List<InvoiceItemRequestDTO>> Create(List<InvoiceItemRequestDTO> model);
        Task<InvoiceItemRequestDTO> Update(int id, InvoiceItemRequestDTO model);
        Task<bool> Delete(int id);
    }
}