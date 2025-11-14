using LeaveManagementSystem.Models;

namespace LeaveManagementSystem.Repository
{
    public interface IEmployeeRepository : IRepository<Employee>
    {
        Task<IEnumerable<Employee>> GetByDepartmentAsync(string department);
    }

}
