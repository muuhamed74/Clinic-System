using Clinic.Domain.DTOs.Drugs;
using Clinic.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Abstraction
{
    public interface IDrugService
    {
        Task<Drug> AddAsync(DrugDto dto);
        Task UpdateAsync(int id, DrugDto dto);
        Task DeleteAsync(int id);
        Task<List<Drug>> GetAllAsync();
    }
}
