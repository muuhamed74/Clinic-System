using Clinic.Domain.DTOs.Invoices;
using Clinic.Domain.Specifications.Clinic.Specifications.Invoices_Spec;
using Service_Abstraction.Generic_Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service_Abstraction
{
    public interface IInvoicesService
    {
        Task<Pagination<InvoiceDto>> GetAllAsync(InvoiceSpecParams specParams);
        Task<InvoiceResultDto> GetInvoicesByDayAsync(DateTime day);
        Task<InvoiceResultDto> GetInvoicesByMonthAsync(int year, int month);
        Task<InvoiceResultDto> GetTodayInvoicesSummaryAsync();
    }
}
