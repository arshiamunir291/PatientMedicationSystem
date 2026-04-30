using System.Data;
using Microsoft.Data.SqlClient;

namespace PatientMedicationSystem.Data.Interfaces
{
    public interface IDbContext
    {
            Task<SqlCommand> CreateCommandAsync(string spName);
            Task<DataTable> ExecuteAsync(SqlCommand command);
            Task<object?> ExecuteScalarAsync(SqlCommand command);
            Task<int> ExecuteNonQueryAsync(SqlCommand command);
    }
}
