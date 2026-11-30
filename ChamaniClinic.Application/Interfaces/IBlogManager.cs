using ChamaniClinic.Application.DTOs;

namespace ChamaniClinic.Application.Interfaces
{
    public interface IBlogManager
    {
        Task<IEnumerable<BlogDto>> GetAllAsync();
        Task<BlogDto?> GetByIdAsync(int id);
    }
}
