using Clinic.Domain.DTOs.Drugs;
using Clinic.Domain.Entites;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Service_Abstraction;

namespace ClinicApiSystem.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DrugsController : ControllerBase
    {
        private readonly IDrugService _drugService;

        public DrugsController(IDrugService drugService)
        {
            _drugService = drugService;
        }

        [HttpPost]
        public async Task<ActionResult<Drug>> Create(DrugDto dto)
        {
            var result = await _drugService.AddAsync(dto);
            return Ok(result);
        }


        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, DrugDto dto)
        {
            await _drugService.UpdateAsync(id, dto);
            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            await _drugService.DeleteAsync(id);
            return NoContent();
        }


        [HttpGet]
        public async Task<ActionResult<List<Drug>>> GetAll()
        {
            var drugs = await _drugService.GetAllAsync();
            return Ok(drugs);
        }
    }
}
