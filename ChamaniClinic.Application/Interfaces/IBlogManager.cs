using ChamaniClinic.Application.DTOs;

namespace ChamaniClinic.Application.Interfaces;

public interface IBlogManager
{
    Task<IEnumerable<BlogDto>> GetAllAsync();
    Task<PagedResultDto<BlogDto>> GetPagedAsync(int page, int pageSize);
    Task<BlogDto?> GetByIdAsync(int id);
}
