using Clinic.Domain.DTOs.Appointments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.DTOs.Doctors
{
    public class DoctorDto
    {
        public int Id { get; set; }
        public string UserId { get; set; }
        public string? FullName { get; set; }
        public string? Specialization { get; set; }
        public IReadOnlyList<AppointmentDto> Appointments { get; set; }
    }
}
