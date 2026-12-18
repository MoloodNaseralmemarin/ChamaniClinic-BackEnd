using ChamaniClinic.Application.DTOs;
using ChamaniClinic.Application.Interfaces;
using ChamaniClinic.Domain.Entities.Blogs;
using ChamaniClinic.Domain.Interfaces;

namespace ChamaniClinic.Application.Services;

public sealed class BlogManager : IBlogManager
{
    private readonly IBlogRepository _repository;

    public BlogManager(IBlogRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<BlogDto>> GetAllAsync()
    {
        var entities = await _repository.GetAllAsync();
        return entities
            .OrderByDescending(blog => blog.CreatedDate)
            .ThenByDescending(blog => blog.Id)
            .Select(Map)
            .ToArray();
    }

    public async Task<PagedResultDto<BlogDto>> GetPagedAsync(int page, int pageSize)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var (items, totalCount) = await _repository.GetPageAsync((page - 1) * pageSize, pageSize);
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        // Deep links can outlive the posts they pointed at: show the last page
        // instead of an empty one when the requested page no longer exists.
        if (totalPages == 0)
        {
            page = 1;
        }
        else if (page > totalPages)
        {
            page = totalPages;
            (items, totalCount) = await _repository.GetPageAsync((page - 1) * pageSize, pageSize);
        }

        return new PagedResultDto<BlogDto>
        {
            Items = items.Select(Map).ToArray(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };
    }

    public async Task<BlogDto?> GetByIdAsync(int id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity is null ? null : Map(entity);
    }

    private static BlogDto Map(Blog blog)
    {
        return new BlogDto
        {
            Id = blog.Id,
            CreatedDate = blog.CreatedDate,
            Title = blog.Title,
            ShortDescription = blog.ShortDescription,
            FullDescription = blog.FullDescription,
            ImageUrl = blog.ImageUrl
        };
    }
}
