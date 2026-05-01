using Clinic.Domain.Entites;
using Clinic.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.Specifications.Clinic.Specifications.Appointmnts_Spec
{
    public class AppointmentCountSpec : BaseSpecification<Appointment>
    {
        public AppointmentCountSpec(AppointmentSpecParams specParams)
       : base(a =>
           (!specParams.DoctorId.HasValue || a.DoctorId == specParams.DoctorId) &&
            (!specParams.PatientId.HasValue || a.PatientId == specParams.PatientId) &&
            (!specParams.Status.HasValue || a.Status == specParams.Status) &&
            (!specParams.Day.HasValue || a.AppointmentDateTime.Date == specParams.Day.Value.Date) &&
            (!specParams.Month.HasValue || !specParams.Year.HasValue ||
             (a.AppointmentDateTime.Month == specParams.Month && a.AppointmentDateTime.Year == specParams.Year))
       )
        {
        }
    }
}
