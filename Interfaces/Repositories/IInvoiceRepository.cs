using Common.RequestDTO;
using Common.ResponseDTO;

namespace Interfaces.Repositories
{
    public interface IInvoiceRepository
    {
        Task<List<InvoiceResponseDTO>> GetAll();
        Task<InvoiceResponseDTO> GetById(int id);
        Task Add(InvoiceRequestDTO item);
        Task Update(int id, InvoiceRequestDTO item);
        Task Delete(int id);
        Task Save();
    }
}
