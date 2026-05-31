using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SchollApi.Models
{
    public class SchollApiContext : DbContext
    {
         public SchoolApiContext(DbContextOptions<SchoolApiContext> options) : base(options)
        {
            
        }

        public DbSet<Course> Courses {get; set;}
    }
}