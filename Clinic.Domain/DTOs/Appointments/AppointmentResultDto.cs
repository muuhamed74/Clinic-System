using Clinic.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.DTOs.Appointments
{
    public class AppointmentResultDto
    {
        public int AppointmentId { get; set; }

        public DateTime AppointmentDateTime { get; set; }
        public int QueueNumber { get; set; }

        public ConsultationType Type { get; set; }
        public AppointmentStatus Status { get; set; }

        public decimal OriginalFee { get; set; }
        public decimal DiscountAmount { get; set; }
        public decimal FinalFee { get; set; }
    }
}
