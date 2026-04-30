using Microsoft.AspNetCore.Mvc;
using PatientMedicationSystem.Models.ApointmentModels;
using PatientMedicationSystem.Services.Interfaces;

namespace PatientMedicationSystem.Controllers
{
    [ApiController]
    [Route("api/appointments")]
    public class AppointmentsController(IAppointmentService appointmentService) : ControllerBase
    {
        [HttpGet]
        [ProducesResponseType(typeof(List<AppointmentList>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<List<AppointmentList>>> GetAppointments()
        {
            var appointments = await appointmentService.GetAppointments();
            return appointments.Count > 0 ? Ok(appointments) : NoContent();
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(AppointmentList), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<AppointmentList>> GetAppointmentById([FromRoute] int id)
        {
            var appointment = await appointmentService.GetAppointmentById(id);
            return appointment != null ? Ok(appointment) : NotFound();
        }

        [HttpGet("patient/{patientId}")]
        [ProducesResponseType(typeof(List<PatientAppointments>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<List<PatientAppointments>>> GetAppointmentsByPatientId([FromRoute] int patientId)
        {
            var appointments = await appointmentService.GetAppointmentsByPatientId(patientId);
            return appointments.Count > 0 ? Ok(appointments) : NoContent();
        }

        [HttpGet("physician/{physicianId}")]
        [ProducesResponseType(typeof(List<PhysicianAppointments>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<ActionResult<List<PhysicianAppointments>>> GetAppointmentsByPhysicianId([FromRoute] int physicianId)
        {
            var appointments = await appointmentService.GetAppointmentsByPhysicianId(physicianId);
            return appointments.Count > 0 ? Ok(appointments) : NoContent();
        }

        [HttpPost]
        [ProducesResponseType(typeof(int), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<int>> AddAppointment([FromBody] AddAppointment model)
        {
            var result = await appointmentService.AddAppointment(model);
            return Ok(result);
        }

        [HttpPut("{id}")]
        [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<bool>> UpdateAppointment([FromRoute] int id, [FromBody] UpdateAppointment model)
        {
            var result = await appointmentService.UpdateAppointment(id, model);
            return Ok(result);
        }
    }
}
