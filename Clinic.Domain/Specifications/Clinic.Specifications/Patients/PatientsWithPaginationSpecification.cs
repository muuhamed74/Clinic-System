using Clinic.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.Specifications.Clinic.Specifications.Patients
{
    public class PatientsWithPaginationSpecification : BaseSpecification<Patient>
    {
        public PatientsWithPaginationSpecification(PatientSpecParams param)
      : base(p => true)
        {
            ApplyOrderBy(p => p.FullName);

            AddInclude(p => p.Appointments);

            ApplyPaging(
                (param.PageIndex - 1) * param.PageSize,
                param.PageSize
            );
        }
    }
}
