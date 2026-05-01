using Clinic.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.Specifications.Clinic.Specifications.Patients
{
    public class PatientCountSpecification : BaseSpecification<Patient>
    {
        public PatientCountSpecification()
           : base(p => true) 
        {
        }
    }
}
