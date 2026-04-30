using PatientMedicationSystem.Models.PhysicianModels;
namespace PatientMedicationSystem.Services.Interfaces
{
    public interface IPhysicianService
    {
        Task<List<PhysicianList>> GetPhysicians();
        Task<PhysicianDetail?> GetPhysicianById(int id);
        Task<PhysicianList> AddPhysician(AddPhysician physician);
        Task<PhysicianDetail> UpdatePhysician(int id, UpdatePhysician physician);
        Task<bool> DeletePhysician(int id);
        Task<List<PhysicianList>> GetPhysicianWithNoAppointments();
        Task<List<PhysicianWithAppointments>> GetPhysicianWithAppointments();
    }
}
