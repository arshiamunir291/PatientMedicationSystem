using System.Data;
using PatientMedicationSystem.Data.Interfaces;
using PatientMedicationSystem.Entities;
using PatientMedicationSystem.Entities.SpResultEntities;
using PatientMedicationSystem.Repositories.Interfaces;

namespace PatientMedicationSystem.Repositories
{
    public class AppointmentRepository(IDbContext dbContext) : IAppointmentRepository
    {
        public async Task AddAppointmentAsync(Appointment appointment)
        {
            var cmd = await dbContext.CreateCommandAsync("sp_AddAppointment");

            cmd.Parameters.AddWithValue("@patientId", appointment.PatientId);
            cmd.Parameters.AddWithValue("@physicianId", appointment.PhysicianId);
            cmd.Parameters.AddWithValue("@Date", appointment.AppointmentDate.ToDateTime(TimeOnly.MinValue));
            cmd.Parameters.AddWithValue("@Time", appointment.AppointmentTime.ToTimeSpan());
            cmd.Parameters.AddWithValue("@status", appointment.Status);
            cmd.Parameters.AddWithValue("@visitType", appointment.VisitType);

            await dbContext.ExecuteNonQueryAsync(cmd);
        }
        public async Task UpdateAppointmentAsync(int id, string status)
        {
            var cmd = await dbContext.CreateCommandAsync("sp_UpdateAppointmentStatus");

            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@status", status);

            await dbContext.ExecuteNonQueryAsync(cmd);
        }
        public async Task<List<AppointmentListSpEntity>> GetAllAppointmentsAsync()
        {
            var cmd = await dbContext.CreateCommandAsync("sp_GetAllAppointments");

            var table = await dbContext.ExecuteAsync(cmd);

            return table.AsEnumerable().Select(row => new AppointmentListSpEntity
            {
                AppointmentId = Convert.ToInt32(row["AppointmentId"]),
                PatientName = row["PatientName"].ToString()!,
                PhysicianName = row["PhysicianName"].ToString()!,
                AppointmentDate = DateOnly.FromDateTime((DateTime)row["AppointmentDate"]),
                AppointmentTime = TimeOnly.FromTimeSpan((TimeSpan)row["AppointmentTime"]),
                Status = row["Status"].ToString()!
            }).ToList();
        }
        public async Task<AppointmentDetailSpEntity?> GetAppointmentByIdAsync(int id)
        {
            var cmd = await dbContext.CreateCommandAsync("sp_GetAppointmentById");

            cmd.Parameters.AddWithValue("@Id", id);

            var table = await dbContext.ExecuteAsync(cmd);
            var row = table.AsEnumerable().FirstOrDefault();

            if (row == null) return null;

            return new AppointmentDetailSpEntity
            {
                AppointmentId = Convert.ToInt32(row["AppointmentId"]),
                PatientName = row["PatientName"].ToString()!,
                PhysicianName = row["PhysicianName"].ToString()!,
                AppointmentDate = DateOnly.FromDateTime((DateTime)row["AppointmentDate"]),
                AppointmentTime = TimeOnly.FromTimeSpan((TimeSpan)row["AppointmentTime"]),
                Status = row["Status"].ToString()!,
                VisitType = row["VisitType"].ToString()!,
                Notes = row["Notes"] == DBNull.Value ? string.Empty : row["Notes"].ToString()!
            };
        }
        public async Task<List<PhysicianAppointmentsSpEntity>> GetAppointmentsByPhysicianIdAsync(int physicianId)
        {
            var cmd = await dbContext.CreateCommandAsync("sp_GetAppointmentByPhysicianId");

            cmd.Parameters.AddWithValue("@Id", physicianId);

            var table = await dbContext.ExecuteAsync(cmd);

            return table.AsEnumerable().Select(row => new PhysicianAppointmentsSpEntity
            {
                PhysicianId = row.Table.Columns.Contains("PhysicianId") && row["PhysicianId"] != DBNull.Value
                            ? Convert.ToInt32(row["PhysicianId"])
                            : physicianId,

                PhysicianName = row.Table.Columns.Contains("PhysicianName") && row["PhysicianName"] != DBNull.Value
                            ? row["PhysicianName"].ToString()!
                            : string.Empty,
                AppointmentId = Convert.ToInt32(row["AppointmentId"]),
                PatientName = row["PatientName"].ToString()!,
                AppointmentDate = DateOnly.FromDateTime((DateTime)row["AppointmentDate"]),
                AppointmentTime = TimeOnly.FromTimeSpan((TimeSpan)row["AppointmentTime"]),
                Status = row["Status"].ToString()!
            }).ToList();
        }
        public async Task<List<PatientAppointmentsSpEntity>> GetAppointmentsByPatientIdAsync(int patientId)
        {
            var cmd = await dbContext.CreateCommandAsync("sp_GetAppointmentByPatientId");
            cmd.Parameters.AddWithValue("@Id", patientId);

            var table = await dbContext.ExecuteAsync(cmd);

            return table.AsEnumerable().Select(row => new PatientAppointmentsSpEntity
            {
                PatientId = row.Table.Columns.Contains("PatientId") && row["PatientId"] != DBNull.Value
                            ? Convert.ToInt32(row["PatientId"])
                            : patientId,

                PatientName = row.Table.Columns.Contains("PatientName") && row["PatientName"] != DBNull.Value
                            ? row["PatientName"].ToString()!
                            : string.Empty,

                AppointmentId = Convert.ToInt32(row["AppointmentId"]),
                PhysicianName = row["PhysicianName"].ToString()!,
                AppointmentDate = DateOnly.FromDateTime((DateTime)row["AppointmentDate"]),
                AppointmentTime = TimeOnly.FromTimeSpan((TimeSpan)row["AppointmentTime"]),
                Status = row["Status"].ToString()!
            }).ToList();
        }

    }
}