using PatientMedicationSystem.Entities;
using PatientMedicationSystem.Entities.SpResultEntities;
using PatientMedicationSystem.Models.PatientModels;

namespace PatientMedicationSystem.Repositories.Interfaces
{
    public interface IPatientRepository
    {
        Task AddPatientAsync(Patient patient);
        Task UpdatePatientAsync(int id, Patient patient);
        Task DeletePatientAsync(int id);
        Task<List<Patient>> GetAllPatientsAsync();
        Task<Patient?> GetPatientByIdAsync(int id);
        Task<List<PatientAppointmentsSpEntity>> GetPatientWithAppointmentsAsync();
        Task<List<Patient>> GetPatientWithNoAppointmentsAsync();
    }
}