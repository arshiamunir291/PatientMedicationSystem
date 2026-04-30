using AutoMapper;
using PatientMedicationSystem.Entities;
using PatientMedicationSystem.Models.ApointmentModels;
using PatientMedicationSystem.Repositories.Interfaces;
using PatientMedicationSystem.Services.Interfaces;
namespace PatientMedicationSystem.Services
{
    public class AppointmentService(IAppointmentRepository repo, IMapper mapper) : IAppointmentService
    {

        public async Task<List<AppointmentList>> GetAppointments()
        {
            var data = await repo.GetAllAppointmentsAsync();
            return mapper.Map<List<AppointmentList>>(data);
        }

        public async Task<AppointmentDetail?> GetAppointmentById(int id)
        {
            var data = await repo.GetAppointmentByIdAsync(id);
            return mapper.Map<AppointmentDetail>(data);
        }

        public async Task<AppointmentList> AddAppointment(AddAppointment appointment)
        {
            var entity = mapper.Map<Appointment>(appointment);

            await repo.AddAppointmentAsync(entity);

            var created = await repo.GetAppointmentByIdAsync(entity.AppointmentId);

            return mapper.Map<AppointmentList>(created);
        }

        public async Task<AppointmentDetail> UpdateAppointment(int id, UpdateAppointment appointment)
        {
            await repo.UpdateAppointmentAsync(id, appointment.Status!);

            var updated = await repo.GetAppointmentByIdAsync(id);

            return mapper.Map<AppointmentDetail>(updated);
        }

        public async Task<List<AppointmentList>> GetAppointmentsByPatientId(int patientId)
        {
            var data = await repo.GetAppointmentsByPatientIdAsync(patientId);
            return mapper.Map<List<AppointmentList>>(data);
        }

        public async Task<List<AppointmentList>> GetAppointmentsByPhysicianId(int physicianId)
        {
            var data = await repo.GetAppointmentsByPhysicianIdAsync(physicianId);
            return mapper.Map<List<AppointmentList>>(data);
        }
    }
}