using Microsoft.EntityFrameworkCore;
using SpeedMeterJobCard.Models;

namespace SpeedMeterJobCard.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<JobCard> JobCards => Set<JobCard>();
    public DbSet<VehicleConditionItem> VehicleConditionItems => Set<VehicleConditionItem>();
}