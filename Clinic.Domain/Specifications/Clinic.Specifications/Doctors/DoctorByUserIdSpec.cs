using Clinic.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.Specifications.Clinic.Specifications.Doctors
{
    public class DoctorByUserIdSpec : BaseSpecification<Doctor>
    {
        public DoctorByUserIdSpec(string userId)
            : base(d => d.UserId == userId)
        {
            AddInclude(d => d.Appointments);
        }
    }
}
