using PatientMedicationSystem.Models.PhysicianModels;

namespace PatientMedicationSystem.Controllers.Interfaces
{
    public interface IAppointmentController
    {
        Task<List<PhysicianList>> GetPhysicians();
        Task<PhysicianList?> GetPhysicianById(int id);
        Task<List<PhysicianWithAppointments>> GetPhysicianWithAppointments();
        Task<List<PhysicianList>> GetPhysicianWithNoAppointments();
        Task<int> AddPhysician(AddPhysician model);
        Task<bool> UpdatePhysician(int id, UpdatePhysician model);
        Task<bool> DeletePhysician(int id);
    }
}
