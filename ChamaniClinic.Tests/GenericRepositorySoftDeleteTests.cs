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
        var active = CreateBlog("Active article");
        var deleted = CreateBlog("Deleted article");
        deleted.IsDeleted = true;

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
        var deleted = CreateBlog("Deleted article");
        deleted.IsDeleted = true;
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
        var blog = CreateBlog("Article");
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

    [Fact]
    public async Task GetPageAsync_ReturnsNewestFirstAndExcludesDeletedRecords()
    {
        await using var context = CreateContext();
        var first = CreateBlog("Oldest", DateTime.UtcNow.AddDays(-3));
        var second = CreateBlog("Middle", DateTime.UtcNow.AddDays(-2));
        var newest = CreateBlog("Newest", DateTime.UtcNow.AddDays(-1));
        var deleted = CreateBlog("Deleted", DateTime.UtcNow);
        deleted.IsDeleted = true;

        context.Blogs.AddRange(first, second, newest, deleted);
        await context.SaveChangesAsync();

        var repository = new BlogRepository(context);
        var (items, totalCount) = await repository.GetPageAsync(skip: 0, take: 2);

        Assert.Equal(3, totalCount);
        Assert.Equal(2, items.Count);
        Assert.Equal(new[] { "Newest", "Middle" }, items.Select(item => item.Title));
    }

    private static Blog CreateBlog(string title, DateTime? createdDate = null)
    {
        return new Blog
        {
            Title = title,
            ShortDescription = "Summary",
            FullDescription = "Content",
            ImageUrl = "/article.jpg",
            CreatedDate = createdDate ?? DateTime.UtcNow
        };
    }
}
