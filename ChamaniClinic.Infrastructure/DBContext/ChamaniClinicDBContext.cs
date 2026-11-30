using ChamaniClinic.Domain.Entities.Blogs;
using ChamaniClinic.Domain.Entities.Certificates;
using ChamaniClinic.Domain.Entities.Services;
using Microsoft.EntityFrameworkCore;

namespace ChamaniClinic.Infrastructure.DBContext
{
    public class ChamaniClinicDBContext : DbContext
    {
        public ChamaniClinicDBContext(DbContextOptions<ChamaniClinicDBContext> options) : base(options)
        {
        }

        public virtual DbSet<Service> Services { get; set; }
        public virtual DbSet<Blog> Blogs { get; set; }
        public virtual DbSet<Certificate> Certificates { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Service>().HasQueryFilter(entity => !entity.IsDeleted);
            modelBuilder.Entity<Blog>().HasQueryFilter(entity => !entity.IsDeleted);
            modelBuilder.Entity<Certificate>().HasQueryFilter(entity => !entity.IsDeleted);
        }
    }
}
