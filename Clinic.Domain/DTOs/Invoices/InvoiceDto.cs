using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.DTOs.Invoices
{
    public class InvoiceDto
    {
        public int AppointmentId { get; set; }

        public decimal OriginalAmount { get; set; }
        public decimal Discount { get; set; }
        public decimal PaidAmount { get; set; }

        public decimal FinalAmount { get; set; }
        public decimal Balance { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
