using Clinic.Domain.DTOs.Account;
using Clinic.Domain.DTOs.Doctors;
using Clinic.Domain.Entites;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Service_Abstraction;
using System.Security.Claims;

namespace ClinicApiSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DoctorsController : ControllerBase
    {
        private readonly IAccountService _loginService;
        private readonly IDoctorService _doctorService;
        private readonly UserManager<Appuser> _userManager;

        public DoctorsController(IDoctorService doctorService,
            UserManager<Appuser> userManager,
            IAccountService loginService)
        {
            _doctorService = doctorService;
            _userManager = userManager;
            _loginService = loginService;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto loginRequest)
        {
            var result = await _loginService.LoginAsync(loginRequest);

            if (result == null)
            {
                return Unauthorized("Invalid username or password.");
            }
            return Ok(result);
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMyData()
        {
            var userId = _userManager.GetUserId(User);
            var dto = await _doctorService.GetByUserIdAsync(userId);
            return Ok(dto);
        }

        //[Authorize(Roles = "Admin")]
        //[HttpPost]
        //public async Task<IActionResult> CreateDoctor(CreateDoctorDto dto)
        //{
        //    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        //    var doctor = await _doctorService.CreateAsync(userId, dto);

        //    return Ok(doctor);
        //}

        [HttpPut("me")]
        public async Task<IActionResult> UpdateMyData(DoctorUpdateDto dto)
        {
            var userId = _userManager.GetUserId(User);
            var updated = await _doctorService.UpdateAsync(userId, dto);
            return Ok(updated);
        }


        [HttpGet("lookup")]
        public async Task<IActionResult> GetDoctorsLookup()
        {
            var doctors = await _doctorService.GetDoctorsLookupAsync();
            return Ok(doctors);
        }
    }
}
