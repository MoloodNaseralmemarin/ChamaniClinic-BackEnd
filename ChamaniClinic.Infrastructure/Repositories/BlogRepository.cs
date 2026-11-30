using ChamaniClinic.Domain.Entities.Blogs;
using ChamaniClinic.Domain.Interfaces;
using ChamaniClinic.Infrastructure.DBContext;
using Microsoft.EntityFrameworkCore;

namespace ChamaniClinic.Infrastructure.Repositories;

public sealed class BlogRepository : GenericRepository<Blog>, IBlogRepository
{
    private readonly ChamaniClinicDBContext _context;

    public BlogRepository(ChamaniClinicDBContext context) : base(context)
    {
        _context = context;
    }

    public async Task<(IReadOnlyList<Blog> Items, int TotalCount)> GetPageAsync(int skip, int take)
    {
        var query = _context.Blogs.AsNoTracking();
        var totalCount = await query.CountAsync();

        var items = await query
            .OrderByDescending(blog => blog.CreatedDate)
            .ThenByDescending(blog => blog.Id)
            .Skip(skip)
            .Take(take)
            .ToListAsync();

        return (items, totalCount);
    }
}
