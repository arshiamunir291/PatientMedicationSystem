using PatientMedicationSystem.Models.ApointmentModels;
namespace PatientMedicationSystem.Services.Interfaces
{
    public interface IAppointmentService
    {
        Task<List<AppointmentList>> GetAppointments();
        Task<AppointmentDetail?> GetAppointmentById(int id);
        Task<AppointmentList> AddAppointment(AddAppointment appointment);
        Task<AppointmentDetail> UpdateAppointment(int id, UpdateAppointment appointment);
        Task<List<AppointmentList>> GetAppointmentsByPatientId(int patientId);
        Task<List<AppointmentList>> GetAppointmentsByPhysicianId(int physicianId);
    }
}
