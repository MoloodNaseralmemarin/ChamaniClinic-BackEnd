using ChamaniClinic.Domain.Entities.Blogs;
using ChamaniClinic.Infrastructure.DBContext;
using ChamaniClinic.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ChamaniClinic.Tests;

public class GenericRepositorySoftDeleteTests
{
    private static ChamaniClinicDBContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ChamaniClinicDBContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ChamaniClinicDBContext(options);
    }

    [Fact]
    public async Task GetAllAsync_ExcludesSoftDeletedBlogs()
    {
        await using var context = CreateContext();
        var active = new Blog
        {
            Title = "Active article",
            ShortDescription = "Summary",
            FullDescription = "Content",
            ImageUrl = "/active.jpg"
        };
        var deleted = new Blog
        {
            Title = "Deleted article",
            ShortDescription = "Summary",
            FullDescription = "Content",
            ImageUrl = "/deleted.jpg",
            IsDeleted = true
        };

        context.Blogs.AddRange(active, deleted);
        await context.SaveChangesAsync();

        var repository = new GenericRepository<Blog>(context);
        var results = await repository.GetAllAsync();

        var result = Assert.Single(results);
        Assert.Equal(active.Id, result.Id);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNullForSoftDeletedBlog()
    {
        await using var context = CreateContext();
        var deleted = new Blog
        {
            Title = "Deleted article",
            ShortDescription = "Summary",
            FullDescription = "Content",
            ImageUrl = "/deleted.jpg",
            IsDeleted = true
        };

        context.Blogs.Add(deleted);
        await context.SaveChangesAsync();

        var repository = new GenericRepository<Blog>(context);

        var result = await repository.GetByIdAsync(deleted.Id);

        Assert.Null(result);
    }

    [Fact]
    public async Task DeleteAsync_MarksEntityDeletedWithoutRemovingIt()
    {
        await using var context = CreateContext();
        var blog = new Blog
        {
            Title = "Article",
            ShortDescription = "Summary",
            FullDescription = "Content",
            ImageUrl = "/article.jpg"
        };

        context.Blogs.Add(blog);
        await context.SaveChangesAsync();

        var repository = new GenericRepository<Blog>(context);
        await repository.DeleteAsync(blog.Id);

        var persisted = await context.Blogs
            .IgnoreQueryFilters()
            .SingleAsync(item => item.Id == blog.Id);

        Assert.True(persisted.IsDeleted);
        Assert.NotNull(persisted.ModifiedDate);
        Assert.Null(await repository.GetByIdAsync(blog.Id));
    }
}
