using Microsoft.Data.SqlClient;
using Rohit12.DataUtility;
using Rohit12.Models;
using System.Data;

namespace Rohit12.Repositories
{
    public class Registration : IRegistration
    {
        public async Task<int> AddRegister(Register objRegister)
        {
            SqlParameter[] arrParams =
            {
                new SqlParameter("@chvStudentName", objRegister.StudentName),
                new SqlParameter("@chvStudentEmail", objRegister.StudentEmail),
                new SqlParameter("@chvStudentMobile", objRegister.StudentPhone)
            };
            return await DataHelper.ExecuteNonQueryWithReturnVal("[Users].[usp_AddStudent]", arrParams);
        }
        public async Task<int> DeleteRegister(Register objRegister)
        {
            SqlParameter[] arrParams =
            {
                new SqlParameter("@intStudentID", objRegister.StudentID)
            };
            return await DataHelper.ExecuteNonQueryWithReturnVal("[Users].[usp_DeleteStudent]", arrParams);
        }
        public async Task<DataTable> GetCourses()
        {
            SqlParameter[] arrParams =
            {
            };
            return await DataHelper.GetDataTableAsync("[Users].[usp_GetCourses]", arrParams);
        }
        public async Task<DataTable> GetRegisters()
        {
            SqlParameter[] arrParams =
            {
                new SqlParameter("@intPageSize", 10),
                new SqlParameter("@intPageNumber", 1)
            };
            return await DataHelper.GetDataTableAsync("[Users].[usp_GetStudents]", arrParams);
        }
        public async Task<int> UpdateRegister(Register objRegister)
        {
            throw new NotImplementedException();
        }
    }
}
