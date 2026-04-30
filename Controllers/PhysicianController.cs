using Microsoft.AspNetCore.Mvc;
using PatientMedicationSystem.Models.PhysicianModels;
using PatientMedicationSystem.Services.Interfaces;

namespace PatientMedicationSystem.Controllers
{
    [ApiController]
    [Route("api/physicians")]
    public class PhysicianController(IPhysicianService physicianService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(List<PhysicianList>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<List<PhysicianList>>> GetPhysicians()
        {
            var physicians = await physicianService.GetPhysicians();
            return physicians.Count > 0 ? Ok(physicians) : NoContent();
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(PhysicianList), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PhysicianList>> GetPhysicianById([FromRoute] int id)
        {
            var physician = await physicianService.GetPhysicianById(id);
            return physician != null ? Ok(physician) : NotFound();
        }

        [HttpGet("with-appointments")]
        [ProducesResponseType(typeof(List<PhysicianWithAppointments>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<List<PhysicianWithAppointments>>> GetPhysicianWithAppointments()
        {
            var physicians = await physicianService.GetPhysicianWithAppointments();
            return physicians.Count > 0 ? Ok(physicians) : NoContent();
        }

        [HttpGet("without-appointments")]
        [ProducesResponseType(typeof(List<PhysicianList>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<List<PhysicianList>>> GetPhysicianWithNoAppointments()
        {
            var physicians = await physicianService.GetPhysicianWithNoAppointments();
            return physicians.Count > 0 ? Ok(physicians) : NoContent();
        }

        [HttpPost]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> AddPhysician([FromBody] AddPhysician model)
        {
            var result = await physicianService.AddPhysician(model);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> UpdatePhysician([FromRoute] int id, [FromBody] UpdatePhysician model)
        {
            var result = await physicianService.UpdatePhysician(id, model);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> DeletePhysician([FromRoute] int id)
        {
            var result = await physicianService.DeletePhysician(id);
            return Ok(result);
        }
    }
}
