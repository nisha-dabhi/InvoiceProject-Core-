using Common.DTO;
using Common.ResponseDTO;

namespace Interfaces.Repositories
{
    public interface IBillRepository
    {
        Task<List<BillResponseDTO>> GetAll();
        Task<BillResponseDTO> GetById(int id);
        Task<List<BillResponseDTO>> GetByCustomerId(int customerId);
        Task<BillRequestDTO> Create(BillRequestDTO model);
        Task<List<BillRequestDTO>> CreateBulk(List<BillRequestDTO> models);
        Task<BillRequestDTO> Update(int id, BillRequestDTO model);
        Task<bool> Delete(int id);
        List<BillResponseDTO> GetByInvoiceNo(string invoiceNo);
    }
}
