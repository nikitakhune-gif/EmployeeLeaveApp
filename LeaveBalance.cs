using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models
{
    public class LeaveBalance
    {
        [Key]
        public int BalanceID { get; set; }
        [Required]
        public int EmployeeID { get; set; }
        [Required]
        public int LeaveTypeID { get; set; }
        [Required]
        public int Year { get; set; }
        [Required]
        public int TotalAllocated { get; set; }
        [Required]
        public int UsedLeaves { get; set; }
        [Required]

        public int RemainingLeaves => TotalAllocated - UsedLeaves;

        public Employee Employee { get; set; }
        [Required]
        public LeaveType LeaveType { get; set; }
    }
}
