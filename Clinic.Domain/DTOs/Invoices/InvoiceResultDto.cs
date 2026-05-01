using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.DTOs.Invoices
{
    public class InvoiceResultDto
    {
        public int Count { get; set; }                
        public decimal TotalRevenue { get; set; }      
        public IReadOnlyList<InvoiceDto> Data { get; set; }
    }
}
