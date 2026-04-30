using PatientMedicationSystem.Models.ApointmentModels;

namespace PatientMedicationSystem.Models.PatientModels
{
    public class PatientWithAppointments
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; } = null!;
        public List<PatientAppointments> Appointments { get; set; } = new();
    }
}
