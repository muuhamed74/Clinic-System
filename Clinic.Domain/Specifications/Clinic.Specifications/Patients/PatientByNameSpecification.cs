using Clinic.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;


namespace Clinic.Domain.Specifications.Clinic.Specifications.Patients
{
    public class PatientByNameSpecification : BaseSpecification<Patient>
    {
        public PatientByNameSpecification(string name)
        : base(p => p.FullName.Contains(name))
        {
            ApplyOrderBy(p => p.FullName);
        }
    }
}
