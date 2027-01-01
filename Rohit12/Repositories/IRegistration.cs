using Rohit12.Models;
using System.Data;

namespace Rohit12.Repositories
{
    public interface IRegistration
    {
        Task<int> AddRegister(Register objRegister);
        Task<int> UpdateRegister(Register objRegister);
        Task<int> DeleteRegister(Register objRegister);
        Task<DataTable> GetRegisters();
        Task<DataTable> GetCourses();
    }
}
