using System.ComponentModel.DataAnnotations;

namespace PatientMedicationSystem.Models.PatientModels
{
    public class UpdatePatient
    {
        public string FirstName { get; set; } = null!;
        
        public string LastName { get; set; } = null!;
       
        public string Email { get; set; } = null!;
       
        public string Gender { get; set; } = null!;
      
        public DateOnly DateOfBirth { get; set; }
       
        public string PhoneNumber { get; set; } = null!;
        
        public string City { get; set; } = null!;
    }
}
