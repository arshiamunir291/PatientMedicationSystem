using PatientMedicationSystem.Models.PatientModels;

namespace PatientMedicationSystem.Controllers.Interfaces
{
    public interface IPatientController
    {
        Task<List<PatientList>> GetPatients();
        Task<PatientList?> GetPatientById(int id);
        Task<List<PatientWithAppointments>> GetPatientWithAppointments();
        Task<List<PatientList>> GetPatientWithNoAppointments();
        Task<int> AddPatient(AddPatient model);
        Task<bool> UpdatePatient(int id, UpdatePatient model);
        Task<bool> DeletePatient(int id);
    }
}
