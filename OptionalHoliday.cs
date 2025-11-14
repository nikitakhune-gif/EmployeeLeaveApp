using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models
{
    public class OptionalHoliday
    {
        [Key]
        public int OptionalHolidayID { get; set; }
        public string HolidayName { get; set; }
        public DateTime HolidayDate { get; set; }
        public int Year { get; set; }
    }
}
