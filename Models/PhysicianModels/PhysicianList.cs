namespace PatientMedicationSystem.Models.PhysicianModels
{
    public class PhysicianList
    {
        public int PhysicianId { get; set; }
        public string FullName { get; set; } = null!;
        public string DepartmentName { get; set; } = null!;
    }
}
