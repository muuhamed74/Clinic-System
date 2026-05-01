using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.Entites
{
    public class Invoice : BaseEntity
    {
        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; }

        public decimal OriginalAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal PaidAmount { get; set; }

        public decimal FinalAmount => OriginalAmount - Discount;

        public decimal Balance => PaidAmount - FinalAmount;


        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
