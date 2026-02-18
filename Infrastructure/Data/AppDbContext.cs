using System.Data.Entity;
using Domain.Entities;

namespace Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext() : base("name=AppDbContext")
    {
        Database.SetInitializer<AppDbContext>(null);
    }

    public AppDbContext(string connectionString) : base(connectionString)
    {
        Database.SetInitializer<AppDbContext>(null);
    }

    public DbSet<Company> Companies { get; set; } = null!;
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<Account> Accounts { get; set; } = null!;

    protected override void OnModelCreating(DbModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Add configurations from separate classes
        modelBuilder.Configurations.Add(new Configurations.AccountConfiguration());
        modelBuilder.Configurations.Add(new Configurations.UserConfiguration());
        modelBuilder.Configurations.Add(new Configurations.CompanyConfiguration());
    }
}
