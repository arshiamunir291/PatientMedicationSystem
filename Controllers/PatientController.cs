using Microsoft.AspNetCore.Mvc;
using PatientMedicationSystem.Models.PatientModels;
using PatientMedicationSystem.Services.Interfaces;

namespace PatientMedicationSystem.Controllers
{
    [ApiController]
    [Route("api/patients")]
    public class PatientController(IPatientService patientService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(List<PatientList>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<List<PatientList>>> GetPatients()
        {
            var patients = await patientService.GetPatients();
            return patients.Count > 0 ? Ok(patients) : NoContent();
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(PatientList), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<PatientList>> GetPatientById([FromRoute] int id)
        {
            var patient = await patientService.GetPatientById(id);
            return patient != null ? Ok(patient) : NotFound();
        }

        [HttpGet("with-appointments")]
        [ProducesResponseType(typeof(List<PatientWithAppointments>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<List<PatientWithAppointments>>> GetPatientWithAppointments()
        {
            var patients = await patientService.GetPatientWithAppointments();
            return patients.Count > 0 ? Ok(patients) : NoContent();
        }

        [HttpGet("without-appointments")]
        [ProducesResponseType(typeof(List<PatientList>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<List<PatientList>>> GetPatientWithNoAppointments()
        {
            var patients = await patientService.GetPatientWithNoAppointments();
            return patients.Count > 0 ? Ok(patients) : NoContent();
        }

        [HttpPost]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        public async Task<ActionResult<int>> AddPatient([FromBody] AddPatient model)
        {
            var result = await patientService.AddPatient(model);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> UpdatePatient([FromRoute] int id, [FromBody] UpdatePatient model)
        {
            var result = await patientService.UpdatePatient(id, model);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        public async Task<ActionResult<bool>> DeletePatient([FromRoute] int id)
        {
            var result = await patientService.DeletePatient(id);
            return Ok(result);
        }
    }
}


