using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models
{
    public class LeaveStatus
    {
        [Key]
        public int StatusID { get; set; }
        public string StatusName { get; set; }

        public ICollection<LeaveApplication> LeaveApplications { get; set; }
    }
}
