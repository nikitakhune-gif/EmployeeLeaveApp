using LeaveManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace LeaveManagementSystem.Data
{
    public class LeaveMangDbContext : DbContext
    {
        public LeaveMangDbContext(DbContextOptions<LeaveMangDbContext> options) : base(options)
        {

        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<LeaveType> LeaveTypes { get; set; }
        public DbSet<Holiday> Holidays { get; set; }
        public DbSet<OptionalHoliday> OptionalHolidays { get; set; }
        public DbSet<WeekdayConfig> WeekdaysConfigs { get; set; }
        public DbSet<LeaveStatus> LeaveStatuses { get; set; }
        public DbSet<LeaveApplication> LeaveApplications { get; set; }
        public DbSet<LeaveBalance> LeaveBalances { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Seed basic LeaveStatus
            modelBuilder.Entity<LeaveStatus>().HasData(
                new LeaveStatus { StatusID = 1, StatusName = "Pending" },
                new LeaveStatus { StatusID = 2, StatusName = "Approved" },
                new LeaveStatus { StatusID = 3, StatusName = "Rejected" }
            );
        }

        
    }
}
