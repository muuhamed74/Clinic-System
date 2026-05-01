using Clinic.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.Specifications.Clinic.Specifications.Patients
{
    public class TodayPatientsSpecification : BaseSpecification<Appointment>
    {
        public TodayPatientsSpecification()
        : base(a => a.AppointmentDateTime.Date == DateTime.UtcNow.Date)
        {
            AddInclude(a => a.Patient);
            ApplyOrderBy(a => a.QueueNumber);
        }
    }
}
