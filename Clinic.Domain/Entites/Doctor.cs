using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.Entites
{
    public class Doctor : BaseEntity
    {
        public string UserId { get; set; }
        public string? FullName { get; set; }
        public string? Specialization { get; set; }


        public ICollection<Appointment> Appointments { get; set; }
    }
}
