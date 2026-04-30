using PatientMedicationSystem.Models.ApointmentModels;

namespace PatientMedicationSystem.Models.PhysicianModels
{
    public class PhysicianWithAppointments
    {
        public int PhysicianId { get; set; }
        public string FullName { get; set; } = null!;
        public List<PhysicianAppointments> Appointments { get; set; } = new();
    }
}
