using Common.RequestDTO;
using Common.ResponseDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces.Repositories
{
    public interface IBillInfoRepository
    {
        Task<List<object>> GetAllInfo();
        Task<BillInfoResponseDTO> GetById(int id);
        Task<BillInfoResponseDTO> Create(BillInfoRequestDTO model);
        Task<BillInfoResponseDTO> Update(int id, BillInfoRequestDTO model);
        Task<bool> Delete(int id);
    }
}
