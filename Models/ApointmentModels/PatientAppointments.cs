namespace PatientMedicationSystem.Models.ApointmentModels
{
    public class PatientAppointments
    {
        public int AppointmentId { get; set; }
        public string PhysicianName { get; set; } = null!;
        public DateOnly AppointmentDate { get; set; }
        public TimeOnly AppointmentTime { get; set; }
        public string Status { get; set; } = null!;
    }
}
