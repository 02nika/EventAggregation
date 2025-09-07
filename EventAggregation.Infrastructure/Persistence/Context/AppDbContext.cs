using EventAggregation.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EventAggregation.Infrastructure.Persistence.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Config> Configs { get; set; }
}