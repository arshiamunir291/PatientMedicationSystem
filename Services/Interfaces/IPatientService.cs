using PatientMedicationSystem.Models.PatientModels;

namespace PatientMedicationSystem.Services.Interfaces
{
    public interface IPatientService
    {
        Task<List<PatientList>> GetPatients();
        Task<PatientDetail?> GetPatientById(int id);
        Task<PatientList> AddPatient(AddPatient patient);
        Task<PatientDetail> UpdatePatient(int id, UpdatePatient patient);
        Task<bool> DeletePatient(int id);
        Task<List<PatientList>> GetPatientWithNoAppointments();
        Task<List<PatientWithAppointments>> GetPatientWithAppointments();
    }
}