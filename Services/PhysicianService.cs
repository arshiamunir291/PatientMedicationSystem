using AutoMapper;
using PatientMedicationSystem.Entities;
using PatientMedicationSystem.Models.PhysicianModels;
using PatientMedicationSystem.Models.ApointmentModels;
using PatientMedicationSystem.Repositories.Interfaces;
using PatientMedicationSystem.Services.Interfaces;

namespace PatientMedicationSystem.Services
{
    public class PhysicianService(IPhysicianRepository repo, IMapper mapper) : IPhysicianService
    {
        public async Task<List<PhysicianList>> GetPhysicians()
        {
            var data = await repo.GetAllPhysiciansAsync();
            return mapper.Map<List<PhysicianList>>(data);
        }

        public async Task<PhysicianDetail?> GetPhysicianById(int id)
        {
            var data = await repo.GetPhysicianByIdAsync(id);
            return mapper.Map<PhysicianDetail>(data);
        }

        public async Task<PhysicianList> AddPhysician(AddPhysician physician)
        {
            var entity = mapper.Map<Physician>(physician);

            entity.IsAvailable = true; // business rule

            await repo.AddPhysicianAsync(entity);

            return new PhysicianList
            {
                PhysicianId = entity.PhysicianId,
                FullName = entity.FirstName + " " + entity.LastName
            };
        }

        public async Task<PhysicianDetail> UpdatePhysician(int id, UpdatePhysician physician)
        {
            var entity = mapper.Map<Physician>(physician);

            entity.IsAvailable = true;

            await repo.UpdatePhysicianAsync(id, entity);

            var updated = await repo.GetPhysicianByIdAsync(id);

            return mapper.Map<PhysicianDetail>(updated);
        }

        public async Task<bool> DeletePhysician(int id)
        {
            await repo.DeletePhysicianAsync(id);
            return true;
        }

        public async Task<List<PhysicianList>> GetPhysicianWithNoAppointments()
        {
            var data = await repo.GetPhysicianWithNoAppointmentsAsync();
            return mapper.Map<List<PhysicianList>>(data);
        }

        public async Task<List<PhysicianWithAppointments>> GetPhysicianWithAppointments()
        {
            var rows = await repo.GetPhysicianWithAppointmentsAsync();

            var result = rows
                .GroupBy(x => new { x.PhysicianId, x.PhysicianName })
                .Select(g => new PhysicianWithAppointments
                {
                    PhysicianId = g.Key.PhysicianId,
                    FullName = g.Key.PhysicianName,
                    Appointments = g
                        .Where(a => a.AppointmentId != 0)
                        .Select(a => new PhysicianAppointments
                        {
                            AppointmentId = a.AppointmentId,
                            PatientName = a.PatientName,
                            AppointmentDate = a.AppointmentDate,
                            AppointmentTime = a.AppointmentTime,
                            Status = a.Status
                        }).ToList()
                }).ToList();

            return result;
        }
    }
}
