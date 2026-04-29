using Common.RequestDTO;
using Common.ResponseDTO;

namespace Interfaces.Services
{
    public interface IInvoiceService
    {
        Task<List<InvoiceResponseDTO>> GetAll();
        Task<InvoiceResponseDTO> GetById(int id);
        Task<InvoiceRequestDTO> Add(InvoiceRequestDTO item);
        Task<InvoiceRequestDTO> Update(int id, InvoiceRequestDTO item);
        Task<bool> Delete(int id);
    }
}