using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.DTOs.Appointments
{
    public class AppointmentLookupDto
    {
        public int Id { get; set; }
        public DateTime AppointmentDateTime { get; set; }
        public string? DoctorName { get; set; }
        public string? Status { get; set; }
        public decimal Price { get; set; }
    }
}
