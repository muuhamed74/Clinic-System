using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.DTOs.Doctors
{
    public class DoctorUpdateDto
    {
        public string FullName { get; set; }
        public string Specialization { get; set; }
    }
}
