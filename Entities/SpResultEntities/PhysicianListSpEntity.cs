namespace PatientMedicationSystem.Entities.SpResultEntities
{
    public class PhysicianListSpEntity
    {
        public int PhysicianId { get; set; }
        public string FullName { get; set; } = null!;
        public string DepartmentName { get; set; } = null!; 
    }
}
