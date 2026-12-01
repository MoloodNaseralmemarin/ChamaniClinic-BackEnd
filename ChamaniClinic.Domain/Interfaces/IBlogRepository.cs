using ChamaniClinic.Domain.Entities.Blogs;

namespace ChamaniClinic.Domain.Interfaces;

public interface IBlogRepository : IGenericRepository<Blog>
{
    Task<(IReadOnlyList<Blog> Items, int TotalCount)> GetPageAsync(int skip, int take);
}
