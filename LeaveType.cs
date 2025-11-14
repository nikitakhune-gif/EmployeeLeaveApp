using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models
{
    public class LeaveType
    {
        [Key]
        public int LeaveTypeID { get; set; }
        public string LeaveName { get; set; }
        public string Description { get; set; }
        public int MaxDaysAllowed { get; set; }
        public bool IsPaidLeave { get; set; }

        public ICollection<LeaveApplication> LeaveApplications { get; set; }
        public ICollection<LeaveBalance> LeaveBalances { get; set; }
    }
}
