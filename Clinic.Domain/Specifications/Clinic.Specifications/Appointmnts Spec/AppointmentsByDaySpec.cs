using Clinic.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.Specifications.Clinic.Specifications.Appointmnts_Spec
{
    public class AppointmentsByDaySpec : BaseSpecification<Appointment>

    {
        public AppointmentsByDaySpec(DateTime date)
        : base(a =>
            a.AppointmentDateTime >= date.Date &&
            a.AppointmentDateTime < date.Date.AddDays(1))
        {
            AddInclude(a => a.Patient);
            AddInclude(a => a.Doctor);
            ApplyOrderBy(a => a.AppointmentDateTime);
        }
    }
}
