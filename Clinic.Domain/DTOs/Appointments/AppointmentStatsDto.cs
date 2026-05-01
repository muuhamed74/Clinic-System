using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.DTOs.Appointments
{
    public class AppointmentStatsDto
    {
        public int Count { get; set; } 
        public IReadOnlyList<AppointmentListDto> Data { get; set; }
    }
}
