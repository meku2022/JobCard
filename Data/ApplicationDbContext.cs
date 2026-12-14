using Microsoft.EntityFrameworkCore;
using SpeedMeterJobCard.Models;

namespace SpeedMeterJobCard.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<JobCard> JobCards => Set<JobCard>();
    public DbSet<VehicleConditionItem> VehicleConditionItems => Set<VehicleConditionItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<JobCard>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.JobCardNumber).HasMaxLength(50).IsRequired();
            entity.HasIndex(e => e.JobCardNumber).IsUnique();
            entity.Property(e => e.FormNo).HasMaxLength(30);
            entity.Property(e => e.OwnerName).HasMaxLength(150).IsRequired();

            entity.HasMany(e => e.ConditionItems)
                  .WithOne()
                  .HasForeignKey(i => i.JobCardId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<VehicleConditionItem>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Section).HasMaxLength(80).IsRequired();
            entity.Property(e => e.ItemName).HasMaxLength(120).IsRequired();
            entity.Property(e => e.ConditionCode).HasMaxLength(10);
        });
        modelBuilder.Entity<JobCardPhoto>()
    .HasOne(p => p.JobCard)
    .WithMany(j => j.Photos)
    .HasForeignKey(p => p.JobCardId)
    .OnDelete(DeleteBehavior.Cascade);
    }
}