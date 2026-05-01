using Clinic.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.DTOs.Appointments
{
    public class AppointmentListDto
    {
        public int Id { get; set; }

        public string PatientName { get; set; }
        public string PatientPhone { get; set; }

        public string DoctorName { get; set; }

        public DateTime AppointmentDateTime { get; set; }
        public int QueueNumber { get; set; }
        public AppointmentStatus Status { get; set; }

        public decimal FinalFee { get; set; }


        public int TotalAppointments { get; set; }
        public int CompletedAppointments { get; set; }
        public int WaitingAppointments { get; set; }

    }
}
