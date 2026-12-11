using System.Data;
using Dapper;
using Domain.Models;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace Infrastructure.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    static AppDbContext()
    {
        SqlMapper.AddTypeHandler(new DateOnlyTypeHandler());
    }

    public DbSet<Doctor> Doctors { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<Room> Rooms { get; set; }
    public IDbConnection Connection() => new NpgsqlConnection(Database.GetConnectionString());

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Обязательно: настраивает таблицы Identity (AspNetUsers, AspNetRoles ...)
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

        modelBuilder.Entity<Doctor>().Property(x => x.IsActive).HasDefaultValue(true);
        modelBuilder.Entity<Patient>().Property(x => x.IsActive).HasDefaultValue(true);
        modelBuilder.Entity<Room>().Property(x => x.IsActive).HasDefaultValue(true);
        modelBuilder.Entity<Patient>().Property(x => x.CreatedAt).HasDefaultValueSql("now()");
    }
}
