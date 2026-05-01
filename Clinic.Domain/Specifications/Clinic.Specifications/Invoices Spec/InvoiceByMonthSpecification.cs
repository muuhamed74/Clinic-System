using Clinic.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Clinic.Domain.Specifications.Clinic.Specifications.Invoices_Spec
{
    public class InvoiceByMonthSpecification : BaseSpecification<Invoice>
    {
        public InvoiceByMonthSpecification(int year, int month)
       : base(i => i.CreatedAt.Year == year && i.CreatedAt.Month == month)
        {
            AddInclude(q =>
             q.Include(i => i.Appointment)
            .ThenInclude(a => a.Patient)
             );
            ApplyOrderBy(i => i.CreatedAt);
        }
    }
}
