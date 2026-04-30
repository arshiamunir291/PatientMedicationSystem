using PatientMedicationSystem.Entities;
using PatientMedicationSystem.Entities.SpResultEntities;

namespace PatientMedicationSystem.Repositories.Interfaces
{
    public interface IPhysicianRepository
    {
        Task AddPhysicianAsync(Physician physician);
        Task UpdatePhysicianAsync(int id, Physician physician);
        Task DeletePhysicianAsync(int id);
        Task<List<PhysicianListSpEntity>> GetAllPhysiciansAsync();
        Task<PhysicianDetailSpEntity?> GetPhysicianByIdAsync(int id);
        Task<List<PhysicianAppointmentsSpEntity>> GetPhysicianWithAppointmentsAsync();
        Task<List<PhysicianListSpEntity>> GetPhysicianWithNoAppointmentsAsync();
    }
}