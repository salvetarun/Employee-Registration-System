using Microsoft.EntityFrameworkCore;
using EmpRegistrationForm.Models;

namespace EmpRegistrationForm.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext>options):base(options) { }

        public DbSet<Employee> Employees { get; set; }

    }
}
