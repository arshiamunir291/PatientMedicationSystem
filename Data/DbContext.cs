using System.Data;
using Microsoft.Data.SqlClient;
using PatientMedicationSystem.Data.Interfaces;

namespace PatientMedicationSystem.Data
{
    public class DbContext(IConfiguration configuration) : IDbContext
    {
        private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection")!;

        public async Task<SqlCommand> CreateCommandAsync(string spName)
        {
            var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();

            var command = new SqlCommand(spName, connection)
            {
                CommandType = CommandType.StoredProcedure
            };

            return command;
        }

        public async Task<DataTable> ExecuteAsync(SqlCommand command)
        {
            using var reader = await command.ExecuteReaderAsync();
            var table = new DataTable();
            table.Load(reader);

            await command.Connection!.CloseAsync();
            return table;
        }

        public async Task<object?> ExecuteScalarAsync(SqlCommand command)
        {
            var result = await command.ExecuteScalarAsync();
            await command.Connection!.CloseAsync();
            return result;
        }

        public async Task<int> ExecuteNonQueryAsync(SqlCommand command)
        {
            var result = await command.ExecuteNonQueryAsync();
            await command.Connection!.CloseAsync();
            return result;
        }
    }
}