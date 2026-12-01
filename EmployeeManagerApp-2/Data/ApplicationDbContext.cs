using Microsoft.EntityFrameworkCore;
using EmployeeManagerApp_2.Models;

namespace EmployeeManagerApp_2.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Equipment> Equipment { get; set; }
    }
}
