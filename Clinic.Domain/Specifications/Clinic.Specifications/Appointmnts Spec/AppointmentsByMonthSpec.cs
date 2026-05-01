using Clinic.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.Specifications.Clinic.Specifications
{
    public class AppointmentsByMonthSpec : BaseSpecification<Appointment>
    {
        public AppointmentsByMonthSpec(int year, int month)
       : base(a =>
            a.AppointmentDateTime >= new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc) &&
            a.AppointmentDateTime < new DateTime(year, month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(1))
        {
            AddInclude(a => a.Patient);
            AddInclude(a => a.Doctor);
            ApplyOrderBy(a => a.AppointmentDateTime);
        }
    }
}
