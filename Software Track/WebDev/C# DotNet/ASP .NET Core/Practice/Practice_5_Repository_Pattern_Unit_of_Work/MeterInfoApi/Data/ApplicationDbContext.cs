using MeterInfoApi.Models;
using Microsoft.EntityFrameworkCore;

namespace MeterInfoApi.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options) :base(options)
            {}

        public DbSet<MeterInfo> Meters {get; set;}
        public DbSet<CommandLog> CommandLogs {get; set;}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CommandLog>(entity =>
            {
                entity.HasOne(c => c.MeterInfo)
                    .WithMany(m => m.CommandLogs)
                    .HasForeignKey(c => c.MeterInfoId);
            });

            modelBuilder.Entity<MeterInfo>(entity =>
            {
                entity.HasKey(m => m.ID);
                
                entity.HasIndex(m => m.MeterNumber)
                    .IsUnique();
            });
        }
    }
}