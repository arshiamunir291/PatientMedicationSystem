namespace PatientMedicationSystem.Models.PatientModels
{
    public class PatientDetail
    {
        public int PatientID { get; set; }
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string City { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
    }
}
