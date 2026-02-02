using System.Collections.Generic;
using System.Reflection.Emit;
using GoshawOperationsManager.Models;

//using GoshawOperationsManager_MVC.Components.Pages;
using GoshawOperationsManager_MVC.Models;
using GoshawOperationsManager_MVC.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

//using GoshawOperationsManager_MVC.Models.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace GoshawOperationsManager_MVC.Data
{
    public class GoshawDbContext : IdentityDbContext<ApplicationUser>
    {
        public GoshawDbContext(DbContextOptions<GoshawDbContext> options) : base(options) { }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<Job> Jobs { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Inventory> Inventory { get; set; }
        public DbSet<Employee> Employees { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Job → Client (no reverse navigation in Client)
            modelBuilder.Entity<Job>()
                .HasOne(j => j.Client)
                .WithMany() // no Client.Jobs defined
                .HasForeignKey(j => j.ClientID);

            // Job → Service (reverse navigation exists: Service.Jobs)
            modelBuilder.Entity<Job>()
                .HasOne(j => j.Service)
                .WithMany(s => s.Jobs)
                .HasForeignKey(j => j.ServiceID);

            modelBuilder.Entity<Payment>()
            .HasOne(p => p.Job)
            .WithMany()
            .HasForeignKey(p => p.JobID);
        }
    }

}
