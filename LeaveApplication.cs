using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models
{
    public class LeaveApplication
    {
        [Key]
        public int LeaveAppID { get; set; }
        [Required]
        public int EmployeeID { get; set; }
        [Required]
        public int LeaveTypeID { get; set; }
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        [Required]
        public string Reason { get; set; }
        [Required]
        public int StatusID { get; set; }
        [Required]
        public DateTime AppliedDate { get; set; }
        [Required]
        public string ApprovedBy { get; set; }
        [Required]

        public Employee Employee { get; set; }
        [Required]
        public LeaveType LeaveType { get; set; }
        [Required]
        public LeaveStatus LeaveStatus { get; set; }
    }
}
