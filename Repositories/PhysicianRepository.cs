using System.Data;
using PatientMedicationSystem.Data.Interfaces;
using PatientMedicationSystem.Entities;
using PatientMedicationSystem.Entities.SpResultEntities;
using PatientMedicationSystem.Repositories.Interfaces;

namespace PatientMedicationSystem.Repositories
{
    public class PhysicianRepository(IDbContext dbContext) : IPhysicianRepository
    {
        public async Task AddPhysicianAsync(Physician physician)
        {
            var cmd = await dbContext.CreateCommandAsync("sp_AddPhysician");
            cmd.Parameters.AddWithValue("@firstName", physician.FirstName);
            cmd.Parameters.AddWithValue("@lastName", physician.LastName);
            cmd.Parameters.AddWithValue("@specialization", physician.Specialization);
            cmd.Parameters.AddWithValue("@consultationFee", physician.ConsultationFee);
            cmd.Parameters.AddWithValue("@departmentId", physician.DepartmentId);
            await dbContext.ExecuteNonQueryAsync(cmd);
        }
        public async Task UpdatePhysicianAsync(int id, Physician physician)
        {
            var cmd = await dbContext.CreateCommandAsync("sp_UpdatePhysician");

            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@firstName", physician.FirstName);
            cmd.Parameters.AddWithValue("@lastName", physician.LastName);
            cmd.Parameters.AddWithValue("@specialization", physician.Specialization);
            cmd.Parameters.AddWithValue("@consultationFee", physician.ConsultationFee);
            cmd.Parameters.AddWithValue("@departmentId", physician.DepartmentId);

            await dbContext.ExecuteNonQueryAsync(cmd);
        }
        public async Task DeletePhysicianAsync(int id)
        {
            var cmd = await dbContext.CreateCommandAsync("sp_DeletePhysician");

            cmd.Parameters.AddWithValue("@Id", id);

            await dbContext.ExecuteNonQueryAsync(cmd);
        }
        public async Task<List<PhysicianListSpEntity>> GetAllPhysiciansAsync()
        {
            var cmd = await dbContext.CreateCommandAsync("sp_GetAllPhysicians");

            var table = await dbContext.ExecuteAsync(cmd);

            return table.AsEnumerable().Select(row => new PhysicianListSpEntity
            {
                PhysicianId = Convert.ToInt32(row["PhysicianId"]),
                FullName = row["FullName"].ToString()!,
                DepartmentName = row["DepartmentName"].ToString()!
            }).ToList();
        }
        public async Task<PhysicianDetailSpEntity?> GetPhysicianByIdAsync(int id)
        {
            var cmd = await dbContext.CreateCommandAsync("sp_GetPhysicianById");

            cmd.Parameters.AddWithValue("@Id", id);

            var table = await dbContext.ExecuteAsync(cmd);
            var row = table.AsEnumerable().FirstOrDefault();

            if (row == null) return null;

            return new PhysicianDetailSpEntity
            {
                PhysicianId = Convert.ToInt32(row["PhysicianId"]),
                FullName = row["FullName"].ToString()!,
                Specialization = row["Specialization"].ToString()!,
                ConsultationFee = Convert.ToDecimal(row["ConsultationFee"]),
                IsAvailable = Convert.ToBoolean(row["IsAvailable"]),
                DepartmentName = row["DepartmentName"].ToString()!
            };
        }
        public async Task<List<PhysicianAppointmentsSpEntity>> GetPhysicianWithAppointmentsAsync()
        {
            var cmd = await dbContext.CreateCommandAsync("sp_GetPhysicianWithAppointments");

            var table = await dbContext.ExecuteAsync(cmd);

            return table.AsEnumerable().Select(row => new PhysicianAppointmentsSpEntity
            {
                PhysicianId = row["PhysicianId"] == DBNull.Value
                    ? 0
                    : Convert.ToInt32(row["PhysicianId"]),
                AppointmentId = row["AppointmentId"] == DBNull.Value
                    ? 0
                    : Convert.ToInt32(row["AppointmentId"]),

                PhysicianName = row["PhysicianName"].ToString()!,

                PatientName = row["PatientName"] == DBNull.Value
                    ? string.Empty
                    : row["PatientName"].ToString()!,

                AppointmentDate = DateOnly.FromDateTime((DateTime)row["AppointmentDate"]),
               AppointmentTime = TimeOnly.FromTimeSpan((TimeSpan)row["AppointmentTime"]),


                Status = row["Status"] == DBNull.Value
                    ? string.Empty
                    : row["Status"].ToString()!
            }).ToList();
        }

        // ✅ PHYSICIANS WITH NO APPOINTMENTS
        public async Task<List<PhysicianListSpEntity>> GetPhysicianWithNoAppointmentsAsync()
        {
            var cmd = await dbContext.CreateCommandAsync("sp_GetPhysicianWithNoAppointments");

            var table = await dbContext.ExecuteAsync(cmd);

            return table.AsEnumerable().Select(row => new PhysicianListSpEntity
            {
                PhysicianId = Convert.ToInt32(row["PhysicianId"]),
                FullName = row["FullName"].ToString()!,
                DepartmentName = row["DepartmentName"].ToString()!
            }).ToList();
        }

    }
}
