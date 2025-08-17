using IVS.BonusServices.BonusService.Repositories.Dal;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace IVS.BonusServices.BonusService.Repositories;

public class BonusDbContext : DbContext
{
    public BonusDbContext(DbContextOptions<BonusDbContext> options) : base(options) { }

    protected override void ConfigureConventions(ModelConfigurationBuilder builder)
    {
        base.ConfigureConventions(builder);

        builder.Properties<DateOnly>()
            .HaveConversion<DateOnlyConverter>()
            .HaveColumnType("date");

        builder.Properties<string>()
            .AreUnicode(false);
        builder.Properties<DateTime>()
            .HavePrecision(7);
    }

    public DbSet<BonusConfiguration> BonusConfigurations { get; set; } = null!;
    public DbSet<BonusConfigurationLog> BonusConfigurationsLog { get; set; } = null!;
    public DbSet<BonusAllocation> BonusAllocations { get; set; } = null!;
    public DbSet<BonusAllocationLog> BonusAllocationsLog { get; set; } = null!;
    public DbSet<TaskRun> TaskRuns  { get; set; } = null!;

    public class DateOnlyConverter : ValueConverter<DateOnly, DateTime>
    {
        public DateOnlyConverter() : base(
            d => d.ToDateTime(TimeOnly.MinValue),
            d => DateOnly.FromDateTime(d))
        { }
    }
}