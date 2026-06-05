using Microsoft.EntityFrameworkCore;

namespace SchollApi.Models;

public class SchollApiContext : DbContext
{
    public SchollApiContext(DbContextOptions<SchollApiContext> options) : base(options)
    {
    }

    public DbSet<Course> Courses { get; set; }
}
