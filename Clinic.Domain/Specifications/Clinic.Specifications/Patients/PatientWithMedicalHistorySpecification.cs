using Clinic.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.Specifications.Clinic.Specifications.Patients
{
    public class PatientWithMedicalHistorySpecification : BaseSpecification<Patient>
    {
        public PatientWithMedicalHistorySpecification(string phone)
        : base(p => p.PhoneNumber == phone)
        {
            AddMedicalIncludes();
        }

        public PatientWithMedicalHistorySpecification(string name, bool isSearchByName)
            : base(p => p.FullName.Contains(name))
        {
            AddMedicalIncludes();
        }

        public PatientWithMedicalHistorySpecification(int id)
             : base(p => p.Id == id)
        {
            AddMedicalIncludes();
        }



        private void AddMedicalIncludes()
        {
            AddInclude(p => p.Appointments);
            ApplyOrderBy(p => p.FullName);
        }
    }
}
