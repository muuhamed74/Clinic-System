using Clinic.Domain.DTOs.Patients;
using Clinic.Domain.Specifications.Clinic.Specifications.Patients;
using Clinic.Service;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service_Abstraction;

namespace ClinicApiSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PatientsController : ControllerBase
    {
        private readonly IPatientService _service;

        public PatientsController(IPatientService service)
        {
            _service = service;
        }

        [HttpPost]
        public async Task<IActionResult> Create(PatientDto dto)
        {
            var id = await _service.CreateAsync(dto);
            return Ok(new { id });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, PatientDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }


        [HttpGet("search")]
        public async Task<IActionResult> SearchByPhone([FromQuery] string phone)
        {
            var patient = await _service.GetByPhoneAsync(phone);

            if (patient == null)
                return NotFound();

            return Ok(patient);
        }

        [HttpGet("search-by-name")]
        public async Task<ActionResult<IReadOnlyList<PatientSearchDto>>> SearchByName(
       [FromQuery] string name)
        {
            var result = await _service.SearchByNameAsync(name);
            return Ok(result);
        }


        [HttpGet("Get-All")]
        public async Task<IActionResult> GetAllPatients(
        [FromQuery] PatientSpecParams param)
        {
            var result = await _service.GetAllAsync(param);
            return Ok(result);
        }


        [HttpGet("doctor/search-phone/{phone}")]
        public async Task<ActionResult<PatientListDto>> GetPatientForDoctor(string phone)
        {
            var patient = await _service.GetPatientMedicalHistoryByPhoneAsync(phone);
            if (patient == null) return NotFound("المريض مش موجود");
            return Ok(patient);
        }

        [HttpGet("doctor/search-name/{name}")]
        public async Task<ActionResult<IReadOnlyList<PatientListDto>>> SearchPatientsForDoctor(string name)
        {
            return Ok(await _service.SearchMedicalHistoryByNameAsync(name));
        }

        [HttpGet("today-queue")]
        public async Task<ActionResult<IReadOnlyList<PatientListDto>>> GetTodayQueue()
        {
            var patients = await _service.GetTodayPatientsForDoctorAsync();
            return Ok(patients);
        }


        [HttpPut("{id}/reset-balance")]
        public async Task<ActionResult> ResetBalance(int id)
        {
            await _service.ResetBalanceAsync(id);
            return Ok(new { message = "تم تصفير حساب المريض بنجاح" });
        }
    }
}
