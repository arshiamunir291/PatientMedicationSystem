using PatientMedicationSystem.Entities;
using PatientMedicationSystem.Entities.SpResultEntities;


namespace PatientMedicationSystem.Repositories.Interfaces
{
    public interface IAppointmentRepository
    {
        Task AddAppointmentAsync(Appointment appointment);
        Task UpdateAppointmentAsync(int id, string Status);
        Task<List<AppointmentListSpEntity>> GetAllAppointmentsAsync();
        Task<AppointmentDetailSpEntity?> GetAppointmentByIdAsync(int id);
        Task<List<PatientAppointmentsSpEntity>> GetAppointmentsByPatientIdAsync(int patientId);
        Task<List<PhysicianAppointmentsSpEntity>> GetAppointmentsByPhysicianIdAsync(int physicianId);

    }
}