using ClinicSystem_Part01.Entites;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace ClinicSystem_Part01.Context
{
    public class ClinicDbContext(DbContextOptions<ClinicDbContext> options) : DbContext(options)
    {

        #region DdSet

        public DbSet<Clinic> clinics { get; set; }

        #endregion

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
        }
    }
}
