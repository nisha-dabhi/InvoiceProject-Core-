using Business.Repositories;
using Common.RequestDTO;
using Common.ResponseDTO;
using Database.Models;
using Interfaces.Repositories;
using Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Service
{
    public class BillInfoService : IBillInfoService
    {
        private readonly IBillInfoRepository _repo;

        public BillInfoService(IBillInfoRepository repo)
        {
            _repo = repo;
        }
        
        public async Task<List<object>> GetAllInfo()
        {
            return await _repo.GetAllInfo();
        }

        public async Task<BillInfoResponseDTO> GetById(int id)
        {
            return await _repo.GetById(id);
        }

        public async Task<BillInfoResponseDTO> Create(BillInfoRequestDTO model)
        {
            return await _repo.Create(model);
        }

        public async Task<BillInfoResponseDTO> Update(int id, BillInfoRequestDTO model)
        {
            return await _repo.Update(id, model);
        }

        public async Task<bool> Delete(int id)
        {
            return await _repo.Delete(id);
        }
    }
}

