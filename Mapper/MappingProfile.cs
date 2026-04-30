using AutoMapper;
using PatientMedicationSystem.Entities;
using PatientMedicationSystem.Entities.SpResultEntities;
using PatientMedicationSystem.Models.ApointmentModels;
using PatientMedicationSystem.Models.PatientModels;
using PatientMedicationSystem.Models.PhysicianModels;

namespace PatientMedicationSystem.Mapper
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Add Models -> Table Entities
            CreateMap<AddPatient, Patient>();
            CreateMap<UpdatePatient, Patient>();

            CreateMap<AddPhysician, Physician>();
            CreateMap<UpdatePhysician, Physician>();

            CreateMap<AddAppointment, Appointment>();

            // Table Entity -> Models
            CreateMap<Patient, PatientList>()
                .ForMember(dest => dest.FullName,
                    opt => opt.MapFrom(src => src.FirstName + " " + src.LastName));

            CreateMap<Patient, PatientDetail>()
                .ForMember(dest => dest.PatientID, opt => opt.MapFrom(src => src.PatientId))
                .ForMember(dest => dest.FullName,
                    opt => opt.MapFrom(src => src.FirstName + " " + src.LastName));

            // SP Entity -> Models
            CreateMap<PhysicianListSpEntity, PhysicianList>();

            CreateMap<PhysicianDetailSpEntity, PhysicianDetail>();

            CreateMap<AppointmentListSpEntity, AppointmentList>();

            CreateMap<AppointmentDetailSpEntity, AppointmentDetail>();

            CreateMap<PatientAppointmentsSpEntity, PatientAppointments>();

            CreateMap<PhysicianAppointmentsSpEntity, PhysicianAppointments>();
            CreateMap<PatientAppointmentsSpEntity, AppointmentList>();
            CreateMap<PhysicianAppointmentsSpEntity, AppointmentList>();
        }
    }
}