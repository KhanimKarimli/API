using Microsoft.EntityFrameworkCore;
using VisionBackend.Entities.EfCore;

namespace VisionBackend.DAL
{
    public class VisionDbContext:DbContext 
    {
        
        public VisionDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Student> Students { get; set; }

	}
}
