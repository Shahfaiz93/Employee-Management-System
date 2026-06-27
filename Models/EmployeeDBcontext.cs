using Microsoft.EntityFrameworkCore;

namespace CRUD.Models
{
    public class EmployeeDBcontext:DbContext
    {
        public EmployeeDBcontext(DbContextOptions options):base (options)
        {
            
        }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Attendance> Attendances { get; set; }
    }
}
