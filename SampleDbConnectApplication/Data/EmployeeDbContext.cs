using Microsoft.EntityFrameworkCore;
using SampleDbConnectApplication.Models;

namespace SampleDbConnectApplication.Data
{
    public class EmployeeDbContext : DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options) : base(options)
        {
                
        }
        public DbSet<Employee> Employees { get;set; } //Converted to table when we apply migration
    }
}