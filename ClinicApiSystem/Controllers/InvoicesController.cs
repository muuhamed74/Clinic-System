using Clinic.Domain.DTOs.Invoices;
using Clinic.Domain.Entites;
using Clinic.Domain.Specifications.Clinic.Specifications.Invoices_Spec;
using Clinic.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Service_Abstraction;

namespace ClinicApiSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoicesController : ControllerBase
    {
        private readonly IInvoicesService _service;
        public InvoicesController(IInvoicesService InvoiceService)
        {
            _service = InvoiceService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllInvoices([FromQuery] InvoiceSpecParams specParams)
        {
            var result = await _service.GetAllAsync(specParams);
            return Ok(result);
        }

        [HttpGet("today")]
        public async Task<ActionResult<InvoiceResultDto>> GetTodayInvoices()
        {
            var result = await _service.GetTodayInvoicesSummaryAsync();
            return Ok(result);
        }



        [HttpGet("invoices/day")]
        public async Task<IActionResult> GetInvoicesByDay([FromQuery] DateTime day)
        {
            var result = await _service.GetInvoicesByDayAsync(day);
            return Ok(result);
        }

        [HttpGet("invoices/month")]
        public async Task<IActionResult> GetInvoicesByMonth([FromQuery] int year, [FromQuery] int month)
        {
            var result = await _service.GetInvoicesByMonthAsync(year, month);
            return Ok(result);
        }





    }
}
