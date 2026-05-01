using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.DTOs.Patients
{
    public class PatientAppointmentDto
    {
        public DateTime Date { get; set; }
        public string? Status { get; set; }
        public string? Note { get; set; }
    }
}
