using Duman.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Duman.Infrastructure.Persistance.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Player> Players { get; set; }
    public DbSet<Config> Configs { get; set; }
}