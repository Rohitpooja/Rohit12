using Microsoft.Data.SqlClient;
using System.Data;

namespace Rohit12.DataUtility
{
    public class DataHelper
    {
        private static string _connectionString;
        public static void Initialize(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection")!;
        }
        private static string GetConnectionString()
        {
            if (string.IsNullOrEmpty(_connectionString))
            {
                throw new InvalidOperationException("DataHelper is not initialized with connection string");
            }
            return _connectionString;
        }
        public static async Task<int> ExecuteNonQueryWithReturnVal(string procName, SqlParameter[] procParams)
        {
            int result = 1;
            try
            {
                using SqlConnection conn = new SqlConnection(GetConnectionString());
                using(SqlCommand cmd = new SqlCommand(procName, conn))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.Clear();
                    foreach (SqlParameter param in procParams)
                    {
                        cmd.Parameters.Add(param);
                    }
                    SqlParameter outputReturn = new SqlParameter("@ReturnValue", SqlDbType.Int);
                    outputReturn.Direction = ParameterDirection.ReturnValue;
                    cmd.Parameters.Add(outputReturn);
                    await conn.OpenAsync();
                    await cmd.ExecuteNonQueryAsync();
                    result = Convert.ToInt32(outputReturn.Value ?? -1);
                }
            }
            catch(Exception ex)
            {
                result = -1;
            }
            return result;
        }
        public static async Task<DataTable> GetDataTableAsync(string procName, SqlParameter[] procParams)
        {
            DataTable dt = new DataTable();
            try
            {

            }
            catch(Exception ex)
            {
                dt = null;
            }
            return dt;
        }
    }
}
