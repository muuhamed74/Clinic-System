using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.DTOs.Doctors
{
    public class DoctorLookupDto
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
    }
}
