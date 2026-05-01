using Clinic.Domain.DTOs.Patients;
using Clinic.Domain.Specifications.Clinic.Specifications.Patients;
using Service_Abstraction.Generic_Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Abstraction
{
    public interface IPatientService
    {
        Task<int> CreateAsync(PatientDto dto);
        Task UpdateAsync(int id, PatientDto dto);
        Task DeleteAsync(int id);
        Task<PatientSearchDto?> GetByPhoneAsync(string phone);
        Task<IReadOnlyList<PatientSearchDto>> SearchByNameAsync(string name);
        Task<Pagination<PatientListDto>> GetAllAsync(PatientSpecParams param);
        Task<PatientListDto?> GetPatientMedicalHistoryByPhoneAsync(string phone);
        Task<IReadOnlyList<PatientListDto>> SearchMedicalHistoryByNameAsync(string name);
        Task<IReadOnlyList<PatientListDto>> GetTodayPatientsForDoctorAsync();
        Task ResetBalanceAsync(int id);
    }
}
