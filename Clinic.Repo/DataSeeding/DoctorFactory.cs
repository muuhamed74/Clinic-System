using Clinic.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Repostori.Dataseeding
{
    public static class DoctorFactory
    {
        public static Doctor Create(string userId)
        {
            return new Doctor
            {
                UserId = userId,
                FullName = "Dr. System Owner",
                Specialization = "General Practitioner",
                Appointments = new List<Appointment>()
            };
        }
    }
}
