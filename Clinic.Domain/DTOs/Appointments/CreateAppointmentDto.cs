using Clinic.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.DTOs.Appointments
{
    public class CreateAppointmentDto
    {
        public int PatientId { get; set; }

        public int DoctorId { get; set; }

        public DateTime AppointmentDateTime { get; set; }
        public ConsultationType Type { get; set; }

        public decimal OriginalFee { get; set; }
        public decimal DiscountPercentage { get; set; } 
        public decimal PaidAmount { get; set; }
    }
}
