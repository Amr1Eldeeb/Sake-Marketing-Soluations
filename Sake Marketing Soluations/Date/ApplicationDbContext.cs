using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Sake_Marketing_Soluations.Models;

namespace Sake_Marketing_Soluations.Date
{
    public class ApplicationDbContext :IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
              : base(options)
        {
        }
        public DbSet<Service> Services { get; set; }

        public DbSet<Employee> Employees { get; set; }
    }
}
