using Clinic.Domain.Entites;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.Specifications.Clinic.Specifications.Invoices_Spec
{
    public class InvoiceByDaySpecification : BaseSpecification<Invoice>
    {
        public InvoiceByDaySpecification(DateTime day)
       : base(CreateExpression(day))
        {
            AddInclude(q =>
                q.Include(i => i.Appointment)
                 .ThenInclude(a => a.Patient)
            );

            ApplyOrderBy(i => i.CreatedAt);
        }

        private static Expression<Func<Invoice, bool>> CreateExpression(DateTime day)
        {
            DateTime startUtc = DateTime.SpecifyKind(day.Date, DateTimeKind.Utc);
            DateTime endUtc = startUtc.AddDays(1);

            return i => i.CreatedAt >= startUtc && i.CreatedAt < endUtc;
        }
    }
}
