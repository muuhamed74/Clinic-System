using Clinic.Domain.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clinic.Domain.Specifications.Clinic.Specifications.Invoices_Spec
{
    public class InvoiceWithPaginationSpec : BaseSpecification<Invoice>
    {
        public InvoiceWithPaginationSpec(InvoiceSpecParams specParams)
       : base(null)
        {
            ApplyOrderByDesc(i => i.CreatedAt);

            ApplyPaging(
                (specParams.PageIndex - 1) * specParams.PageSize,
                specParams.PageSize
            );

            AddInclude(i => i.Appointment);
        }
    }
}
