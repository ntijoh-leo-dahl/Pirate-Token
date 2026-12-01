using Microsoft.EntityFrameworkCore;
using PirateToken.Models;

namespace PirateToken.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Inventory> Inventories => Set<Inventory>();

    public DbSet<User> Users => Set<User>();
}