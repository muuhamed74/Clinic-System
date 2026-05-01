using Clinic.Domain.DTOs.Appointments;
using Clinic.Domain.Entites;
using Clinic.Domain.Specifications.Clinic.Specifications;
using Clinic.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Service_Abstraction;

namespace ClinicApiSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;
        public AppointmentsController(IAppointmentService appointmentService,
            UserManager<Appuser> userManager)
        {
            _appointmentService = appointmentService;
        }


        [HttpPost]
        public async Task<IActionResult> Create(CreateAppointmentDto dto)
        {
            var result = await _appointmentService.CreateAsync(dto);
            return Ok(result);
        }


        [HttpGet("today")]
        public async Task<ActionResult<IReadOnlyList<AppointmentListDto>>> GetToday()
        {
            return Ok(await _appointmentService.GetTodayAppointmentsAsync());
        }

        [HttpGet("by-month")]
        public async Task<ActionResult<IReadOnlyList<AppointmentListDto>>> GetByMonth(
       [FromQuery] int year,
       [FromQuery] int month)
        {
            if (month < 1 || month > 12)
                return BadRequest("Invalid month");

            var result = await _appointmentService.GetAppointmentsByMonthAsync(year, month);

            return Ok(result);
        }

        [HttpPut("{id}/complete")]
        public async Task<ActionResult<AppointmentResultDto>> Complete(int id)
        {
            var result = await _appointmentService.MarkAsCompletedAsync(id);
            return Ok(result);
        }

        [HttpDelete("{id}/cancel")]
        public async Task<ActionResult<AppointmentResultDto>> Cancel(int id)
        {
            var result = await _appointmentService.CancelAppointmentAsync(id);
            return Ok(result);
        }


        [HttpGet("by-day")]
        public async Task<IActionResult> GetByDay([FromQuery] DateTime date)
        {
            var result = await _appointmentService.GetAppointmentsByDayAsync(date);
            return Ok(result);
        }

    }
}
