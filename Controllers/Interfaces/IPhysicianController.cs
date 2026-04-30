using PatientMedicationSystem.Models.ApointmentModels;

namespace PatientMedicationSystem.Controllers.Interfaces
{
    public interface IPhysicianController
    {
        Task<List<AppointmentList>> GetAppointments();
        Task<AppointmentList?> GetAppointmentById(int id);
        Task<List<PatientAppointments>> GetAppointmentsByPatientId(int patientId);
        Task<List<PhysicianAppointments>> GetAppointmentsByPhysicianId(int physicianId);
        Task<int> AddAppointment(AddAppointment model);
        Task<bool> UpdateAppointment(int id, UpdateAppointment model);
    }
}
