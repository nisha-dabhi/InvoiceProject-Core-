using Business.Repositories;
using Common.DTO;
using Common.ResponseDTO;
using Interfaces.Repositories;
using Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Service
{
    public class BillService : IBillService
    {
        private readonly IBillRepository _repo;

        public BillService(IBillRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<BillResponseDTO>> GetAll()
        {
            return await _repo.GetAll();
        }

        public async Task<BillResponseDTO> GetById(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task<List<BillResponseDTO>> GetByCustomerId(int customerId)
        {
            return await _repo.GetByCustomerId(customerId);
        }

        public async Task<BillRequestDTO> Create(BillRequestDTO model)
        {
            return await _repo.Create(model);
        }

        public async Task<List<BillRequestDTO>> CreateBulk(List<BillRequestDTO> models)
        {
            return await _repo.CreateBulk(models);
        }

        public async Task<BillRequestDTO> Update(int id, BillRequestDTO model)
        {
            return await _repo.Update(id, model);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repo.Delete(id);
        }

        public List<BillResponseDTO> GetByInvoiceNo(string invoiceNo)
        {
            return _repo.GetByInvoiceNo(invoiceNo);
        }
    }
}