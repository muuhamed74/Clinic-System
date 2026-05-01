using Clinic.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.Specifications.Clinic.Specifications.Patients
{
    public class PatientWithAppointmentsSpec : BaseSpecification<Patient>
    {
        public PatientWithAppointmentsSpec(string phone)
        : base(p => p.PhoneNumber == phone)
        {
            AddInclude(p => p.Appointments);
            AddInclude(p => p.Appointments.Select(a => a.Doctor));
        }
    }
}
