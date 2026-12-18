using ChamaniClinic.Application.Services;
using ChamaniClinic.Domain.Entities.Blogs;
using ChamaniClinic.Domain.Interfaces;
using Xunit;

namespace ChamaniClinic.Tests;

public class BlogManagerPaginationTests
{
    [Fact]
    public async Task GetPagedAsync_ClampsPageBeyondLastPage()
    {
        var manager = new BlogManager(new FakeBlogRepository(5));

        var result = await manager.GetPagedAsync(page: 99, pageSize: 2);

        Assert.Equal(3, result.Page);
        Assert.Equal(3, result.TotalPages);
        Assert.Single(result.Items);
        Assert.False(result.HasNextPage);
        Assert.True(result.HasPreviousPage);
    }

    [Fact]
    public async Task GetPagedAsync_NormalizesInvalidPagingArguments()
    {
        var manager = new BlogManager(new FakeBlogRepository(3));

        var result = await manager.GetPagedAsync(page: 0, pageSize: 0);

        Assert.Equal(1, result.Page);
        Assert.Equal(1, result.PageSize);
        Assert.Single(result.Items);
        Assert.Equal(3, result.TotalPages);
        Assert.True(result.HasNextPage);
        Assert.False(result.HasPreviousPage);
    }

    [Fact]
    public async Task GetPagedAsync_ReturnsEmptyFirstPageWhenThereAreNoBlogs()
    {
        var manager = new BlogManager(new FakeBlogRepository(0));

        var result = await manager.GetPagedAsync(page: 4, pageSize: 6);

        Assert.Equal(1, result.Page);
        Assert.Equal(0, result.TotalPages);
        Assert.Empty(result.Items);
        Assert.False(result.HasNextPage);
        Assert.False(result.HasPreviousPage);
    }

    private sealed class FakeBlogRepository(int count) : IBlogRepository
    {
        private readonly List<Blog> _blogs = Enumerable.Range(1, count)
            .Select(index => new Blog
            {
                Id = index,
                Title = $"Article {index}",
                CreatedDate = DateTime.UtcNow.AddDays(-index)
            })
            .ToList();

        public Task<(IReadOnlyList<Blog> Items, int TotalCount)> GetPageAsync(int skip, int take)
        {
            var ordered = _blogs.OrderByDescending(blog => blog.CreatedDate).ThenByDescending(blog => blog.Id);
            IReadOnlyList<Blog> items = ordered.Skip(skip).Take(take).ToArray();
            return Task.FromResult((items, _blogs.Count));
        }

        public Task<IEnumerable<Blog>> GetAllAsync() => Task.FromResult<IEnumerable<Blog>>(_blogs);

        public Task<Blog?> GetByIdAsync(int id) => Task.FromResult(_blogs.FirstOrDefault(blog => blog.Id == id));

        public Task<Blog> AddAsync(Blog entity)
        {
            _blogs.Add(entity);
            return Task.FromResult(entity);
        }

        public Task UpdateAsync(Blog entity) => Task.CompletedTask;

        public Task DeleteAsync(int id)
        {
            _blogs.RemoveAll(blog => blog.Id == id);
            return Task.CompletedTask;
        }
    }
}
