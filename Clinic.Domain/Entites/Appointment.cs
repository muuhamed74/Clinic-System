using Clinic.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.Entites
{
    public class Appointment : BaseEntity
    {

        public int PatientId { get; set; }
        public Patient Patient { get; set; }

        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; }

        public DateTime AppointmentDateTime { get; set; }

        public AppointmentStatus Status { get; set; } = AppointmentStatus.Waiting;
        public int QueueNumber { get; set; }

        public ConsultationType Type { get; set; } 

        //public decimal OriginalFee { get; set; }
        //public decimal DiscountAmount { get; set; }
        //public decimal FinalFee { get; set; }

        public Invoice? Invoice { get; set; }
    }
}
