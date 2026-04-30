using AutoMapper;
using PatientMedicationSystem.Entities;
using PatientMedicationSystem.Models.PatientModels;
using PatientMedicationSystem.Models.ApointmentModels;
using PatientMedicationSystem.Repositories.Interfaces;
using PatientMedicationSystem.Services.Interfaces;

namespace PatientMedicationSystem.Services
{
    public class PatientService(IPatientRepository repo, IMapper mapper) : IPatientService
    {
        public async Task<List<PatientList>> GetPatients()
        {
            var data = await repo.GetAllPatientsAsync();
            return mapper.Map<List<PatientList>>(data);
        }

        public async Task<PatientDetail?> GetPatientById(int id)
        {
            var data = await repo.GetPatientByIdAsync(id);
            return mapper.Map<PatientDetail>(data);
        }

        public async Task<PatientList> AddPatient(AddPatient patient)
        {
            var entity = mapper.Map<Patient>(patient);

            await repo.AddPatientAsync(entity);

            return new PatientList
            {
                PatientId = entity.PatientId,
                FullName = entity.FirstName + " " + entity.LastName
            };
        }

        public async Task<PatientDetail> UpdatePatient(int id, UpdatePatient patient)
        {
            var entity = mapper.Map<Patient>(patient);

            await repo.UpdatePatientAsync(id, entity);

            var updated = await repo.GetPatientByIdAsync(id);

            return mapper.Map<PatientDetail>(updated);
        }

        public async Task<bool> DeletePatient(int id)
        {
            await repo.DeletePatientAsync(id);
            return true;
        }

        public async Task<List<PatientList>> GetPatientWithNoAppointments()
        {
            var data = await repo.GetPatientWithNoAppointmentsAsync();
            return mapper.Map<List<PatientList>>(data);
        }

        public async Task<List<PatientWithAppointments>> GetPatientWithAppointments()
        {
            var rows = await repo.GetPatientWithAppointmentsAsync();

            var result = rows
                .GroupBy(x => new { x.PatientId, x.PatientName })
                .Select(g => new PatientWithAppointments
                {
                    PatientId = g.Key.PatientId,
                    PatientName = g.Key.PatientName,
                    Appointments = g
                        .Where(a => a.AppointmentId != 0)
                        .Select(a => new PatientAppointments
                        {
                            AppointmentId = a.AppointmentId,
                            PhysicianName = a.PhysicianName,
                            AppointmentDate = a.AppointmentDate,
                            AppointmentTime = a.AppointmentTime,
                            Status = a.Status
                        }).ToList()
                }).ToList();

            return result;
        }
    }
}