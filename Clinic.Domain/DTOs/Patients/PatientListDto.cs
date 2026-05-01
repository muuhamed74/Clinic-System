using Clinic.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.DTOs.Patients
{
    public class PatientListDto
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public int Age { get; set; }
        public GenderType GenderType { get; set; }
        public string? PhoneNumber { get; set; }


        public string? Complaint { get; set; }
        public string? Diagnosis { get; set; }
        public string? Treatment { get; set; }

        public decimal Balance { get; set; }

        public List<PatientAppointmentDto> PreviousAppointments { get; set; } = new();
    }
}
