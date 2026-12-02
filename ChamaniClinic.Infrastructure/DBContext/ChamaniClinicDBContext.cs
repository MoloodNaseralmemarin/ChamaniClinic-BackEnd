using ChamaniClinic.Domain.Entities.Blogs;
using ChamaniClinic.Domain.Entities.ImageGallery;
using ChamaniClinic.Domain.Entities.Services;
using ChamaniClinic.Domain.Entities.SiteSettings;
using Microsoft.EntityFrameworkCore;

namespace ChamaniClinic.Infrastructure.DBContext;

public class ChamaniClinicDBContext(DbContextOptions<ChamaniClinicDBContext> options) : DbContext(options)
{
    public virtual DbSet<Service> Services { get; set; }
    public virtual DbSet<Blog> Blogs { get; set; }
    public virtual DbSet<ImageGalleryItem> ImageGallery { get; set; }
    public virtual DbSet<SiteSettings> SiteSettings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Service>().HasQueryFilter(entity => !entity.IsDeleted);
        modelBuilder.Entity<Blog>().HasQueryFilter(entity => !entity.IsDeleted);
        modelBuilder.Entity<ImageGalleryItem>().HasQueryFilter(entity => !entity.IsDeleted);
        modelBuilder.Entity<SiteSettings>().HasQueryFilter(entity => !entity.IsDeleted);
    }
}
