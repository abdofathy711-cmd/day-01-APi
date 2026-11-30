using Courses.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace Courses.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Course> Courses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Data Seeding
        modelBuilder.Entity<Course>().HasData(
            new Course { ID = 1, Crs_name = "C#", crs_desc = "C# fundamentals", Duration = 30 },
            new Course { ID = 2, Crs_name = "ASP.NET Core", crs_desc = "Web API and MVC", Duration = 40 },
            new Course { ID = 3, Crs_name = "SQL Server", crs_desc = "Database basics", Duration = 25 }
        );
    }
}