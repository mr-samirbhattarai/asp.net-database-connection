using Oracle.ManagedDataAccess.Client;
using System.Data;

namespace WebApplication1.Services
{
    public class OracleDbService
    {
        private readonly string _connectionString;

        // ✔ Constructor (no return type)
        public OracleDbService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("OracleDb");
        }

        // ✔ Method (has return type)
        public DataTable GetData(string query)
        {
            var dt = new DataTable();

            using (var conn = new OracleConnection(_connectionString))
            {
                conn.Open();
                using (var cmd = new OracleCommand(query, conn))
                using (var adapter = new OracleDataAdapter(cmd))
                {
                    adapter.Fill(dt);
                }
            }

            return dt;
        }
    }
}