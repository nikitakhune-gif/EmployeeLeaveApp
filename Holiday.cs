using System.ComponentModel.DataAnnotations;

namespace LeaveManagementSystem.Models
{
    public class Holiday
    {
        [Key]
        public int HolidayID { get; set; }
        public string HolidayName { get; set; }
        public DateTime HolidayDate { get; set; }
        public bool IsNationalHoliday { get; set; }
    }
}
