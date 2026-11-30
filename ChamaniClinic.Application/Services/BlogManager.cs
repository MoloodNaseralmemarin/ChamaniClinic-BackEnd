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
        var skip = checked((page - 1) * pageSize);
        var (items, totalCount) = await _repository.GetPageAsync(skip, pageSize);

        return new PagedResultDto<BlogDto>
        {
            Items = items.Select(Map).ToArray(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount,
            TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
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
