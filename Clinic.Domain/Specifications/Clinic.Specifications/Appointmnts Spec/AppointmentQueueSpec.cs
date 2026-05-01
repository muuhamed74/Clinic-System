using Clinic.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.Specifications.Clinic.Specifications
{
    public class AppointmentQueueSpec : BaseSpecification<Appointment>
    {
        public AppointmentQueueSpec(int doctorId, DateTime date)
       : base(a =>
           a.DoctorId == doctorId &&
           a.AppointmentDateTime.Date == date.Date)
        {
        }
    }
}
