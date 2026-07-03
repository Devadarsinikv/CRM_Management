using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using CRM_Management.Models;
namespace CRM_Management.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
          : base(options)
        {
        }

        public DbSet<Employee> Employees { get; set; }
        

        public DbSet<Lead> Leads { get; set; }

        public DbSet<CallLog> CallLogs { get; set; }

        public DbSet<FollowUp> FollowUps { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Conversation> Conversations { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Lead>()
                .HasOne(l => l.Employee)
                .WithMany()
                .HasForeignKey(l => l.AssignedEmployeeId);

            
        }
    }
}
