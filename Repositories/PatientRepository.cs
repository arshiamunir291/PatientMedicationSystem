using System.Data;
using PatientMedicationSystem.Data.Interfaces;
using PatientMedicationSystem.Entities;
using PatientMedicationSystem.Entities.SpResultEntities;
using PatientMedicationSystem.Repositories.Interfaces;

namespace PatientMedicationSystem.Repositories
{
    public class PatientRepository(IDbContext dbContext) : IPatientRepository
    {
        public async Task AddPatientAsync(Patient patient)
        {
            var cmd = await dbContext.CreateCommandAsync("sp_AddPatient");
            cmd.Parameters.AddWithValue("@firstName", patient.FirstName);
            cmd.Parameters.AddWithValue("@lastName", patient.LastName);
            cmd.Parameters.AddWithValue("@email", patient.Email);
            cmd.Parameters.AddWithValue("@gender", patient.Gender);
            cmd.Parameters.AddWithValue("@city", patient.City);
            cmd.Parameters.AddWithValue("@phoneNumber", patient.PhoneNumber);
            cmd.Parameters.AddWithValue("@dateOfBirth", patient.DateOfBirth);
            await dbContext.ExecuteNonQueryAsync(cmd);
        }
        public async Task UpdatePatientAsync(int id, Patient patient)
        {
            var cmd = await dbContext.CreateCommandAsync("sp_UpdatePatient");
            cmd.Parameters.AddWithValue("@Id", id);
            cmd.Parameters.AddWithValue("@firstName", patient.FirstName);
            cmd.Parameters.AddWithValue("@lastName", patient.LastName);
            cmd.Parameters.AddWithValue("@email", patient.Email);
            cmd.Parameters.AddWithValue("@gender", patient.Gender);
            cmd.Parameters.AddWithValue("@city", patient.City);
            cmd.Parameters.AddWithValue("@phoneNumber", patient.PhoneNumber);
            cmd.Parameters.AddWithValue("@dateOfBirth", patient.DateOfBirth);
            await dbContext.ExecuteNonQueryAsync(cmd);
        }
        public async Task DeletePatientAsync(int id)
        {
            var cmd = await dbContext.CreateCommandAsync("sp_DeletePatient");
            cmd.Parameters.AddWithValue("@Id", id);
            await dbContext.ExecuteNonQueryAsync(cmd);
        }
        public async Task<List<Patient>> GetAllPatientsAsync()
        {
            var cmd = await dbContext.CreateCommandAsync("sp_GetAllPatients");
            var table = await dbContext.ExecuteAsync(cmd);
            return table.AsEnumerable().Select(row => new Patient
            {
                PatientId = Convert.ToInt32(row["PatientId"]),
                FirstName = row["FirstName"].ToString()!,
                LastName = row["LastName"].ToString()!,
                Gender = row["Gender"].ToString()!,
                City = row["City"].ToString()!,
                PhoneNumber = row["PhoneNumber"].ToString()!,
                Email = row["Email"].ToString()!,
                DateOfBirth = DateOnly.FromDateTime(Convert.ToDateTime(row["DateOfBirth"]))
            }).ToList();
        }
        public async Task<Patient?> GetPatientByIdAsync(int id)
        {
            var cmd = await dbContext.CreateCommandAsync("sp_GetPatientById");
            cmd.Parameters.AddWithValue("@Id", id);
            var table = await dbContext.ExecuteAsync(cmd);
            var row = table.AsEnumerable().FirstOrDefault();
            if (table.Rows.Count == 0) return null;
            return new Patient
            {
                PatientId = Convert.ToInt32(row["PatientId"]),
                FirstName = row["FirstName"].ToString()!,
                LastName = row["LastName"].ToString()!,
                Gender = row["Gender"].ToString()!,
                Email = row["Email"].ToString()!,
                PhoneNumber = row["PhoneNumber"].ToString()!,
                City = row["City"].ToString()!,
                DateOfBirth = DateOnly.FromDateTime(Convert.ToDateTime(row["DateOfBirth"]))
            };
        }
        public async Task<List<PatientAppointmentsSpEntity>> GetPatientWithAppointmentsAsync()
        {
            var cmd = await dbContext.CreateCommandAsync("sp_PatientWithAppointments");

            var table = await dbContext.ExecuteAsync(cmd);

            return table.AsEnumerable().Select(row => new PatientAppointmentsSpEntity
            {
                PatientId = Convert.ToInt32(row["PatientId"]),
                PatientName = row["PatientName"].ToString()!,

                AppointmentId = row["AppointmentId"] == DBNull.Value
                    ? 0
                    : Convert.ToInt32(row["AppointmentId"]),

                PhysicianName = row["PhysicianName"] == DBNull.Value
                    ? string.Empty
                    : row["PhysicianName"].ToString()!,

                AppointmentDate = DateOnly.FromDateTime((DateTime)row["AppointmentDate"]),
                AppointmentTime = TimeOnly.FromTimeSpan((TimeSpan)row["AppointmentTime"]),

                Status = row["Status"] == DBNull.Value
                    ? string.Empty
                    : row["Status"].ToString()!
            }).ToList();
        }

        // ✅ PATIENTS WITH NO APPOINTMENTS (PURE ENTITY)
        public async Task<List<Patient>> GetPatientWithNoAppointmentsAsync()
        {
            var cmd = await dbContext.CreateCommandAsync("sp_PatientWithNoAppointments");

            var table = await dbContext.ExecuteAsync(cmd);

            return table.AsEnumerable().Select(row => new Patient
            {
                PatientId = Convert.ToInt32(row["PatientId"]),
                FirstName = row["FirstName"].ToString()!,
                LastName = row["LastName"].ToString()!,
                Gender = row["Gender"].ToString()!,
                Email = row["Email"].ToString()!,
                PhoneNumber = row["PhoneNumber"].ToString()!,
                City = row["City"].ToString()!,
                DateOfBirth = DateOnly.FromDateTime(Convert.ToDateTime(row["DateOfBirth"]))
            }).ToList();
        }
    }
}