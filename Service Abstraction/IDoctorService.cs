using Clinic.Domain.DTOs.Doctors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Abstraction
{
    public interface IDoctorService
    {
        Task<DoctorDto> GetByUserIdAsync(string userId);
        //Task<DoctorDto> CreateAsync(string userId, CreateDoctorDto dto);

        Task<DoctorDto> UpdateAsync(string userId, DoctorUpdateDto dto);
        Task<IReadOnlyList<DoctorLookupDto>> GetDoctorsLookupAsync();
    }
}
