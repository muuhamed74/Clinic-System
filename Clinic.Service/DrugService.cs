using AutoMapper;
using Clinic.Domain.DTOs.Drugs;
using Clinic.Domain.Entites;
using Clinic.Domain.Repositories;
using Service_Abstraction;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Service
{
    public class DrugService : IDrugService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public DrugService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Drug> AddAsync(DrugDto dto)
        {
            var drug = new Drug { Name = dto.Name };

            await _unitOfWork.Reposit<Drug>().AddAsync(drug);
            await _unitOfWork.CompleteAsync();

            return drug;
        }

        public async Task UpdateAsync(int id, DrugDto dto)
        {
            var repo = _unitOfWork.Reposit<Drug>();
            var drug = await repo.GetByIdAsync(id);

            if (drug == null)
                throw new KeyNotFoundException("Drug not found");

            drug.Name = dto.Name;
            repo.Update(drug);
            await _unitOfWork.CompleteAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var repo = _unitOfWork.Reposit<Drug>();
            var drug = await repo.GetByIdAsync(id);

            if (drug == null)
                throw new KeyNotFoundException("Drug not found");

            repo.Delete(drug);
            await _unitOfWork.CompleteAsync();
        }


        public async Task<List<Drug>> GetAllAsync()
        {
            var drugs = await _unitOfWork.Reposit<Drug>().ListAllAsync();
            return drugs.ToList();
        }
    }
}
