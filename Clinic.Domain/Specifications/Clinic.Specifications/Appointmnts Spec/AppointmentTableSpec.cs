using Clinic.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.Specifications.Clinic.Specifications
{
    public class AppointmentTableSpec : BaseSpecification<Appointment>
    {
        public AppointmentTableSpec(DateTime date)
        : base(a => a.AppointmentDateTime.Date == date.Date)
        {
            AddInclude(a => a.Patient);
            AddInclude(a => a.Doctor);
            ApplyOrderBy(a => a.QueueNumber);
        }
    }
}
