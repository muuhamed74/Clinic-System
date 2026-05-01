using Clinic.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace Clinic.Domain.Specifications.Clinic.Specifications.Patients
{
    public class PatientByPhoneSpecification : BaseSpecification<Patient>
    {
        public PatientByPhoneSpecification(string phone)
       : base(p => p.PhoneNumber == phone)
        {
            ApplyOrderBy(p => p.FullName);
        }
    }
}
