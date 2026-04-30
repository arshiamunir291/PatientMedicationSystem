namespace PatientMedicationSystem.Entities.SpResultEntities
{
    public class PhysicianAppointmentsSpEntity
    {
        public int PhysicianId { get; set; }
        public int AppointmentId { get; set; }
        public string PhysicianName { get; set; } = null!;
        public string PatientName { get; set; } = null!;
        public DateOnly AppointmentDate { get; set; }
        public TimeOnly AppointmentTime { get; set; }
        public string Status { get; set; } = null!;
    }
}
