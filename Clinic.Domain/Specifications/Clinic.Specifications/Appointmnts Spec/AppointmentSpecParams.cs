using Clinic.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.Specifications.Clinic.Specifications.Appointmnts_Spec
{
    public class AppointmentSpecParams
    {
        public int? DoctorId { get; set; }
        public int? PatientId { get; set; }
        public AppointmentStatus? Status { get; set; }
        public DateTime? Day { get; set; }
        public int? Month { get; set; }
        public int? Year { get; set; }

        //public int PageIndex { get; set; } = 1;
        //public int PageSize { get; set; } = 10;

        //public int Skip => (PageIndex - 1) * PageSize;
    }
}
