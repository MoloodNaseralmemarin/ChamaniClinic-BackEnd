using ChamaniClinic.Application.DTOs;

namespace ChamaniClinic.Application.Interfaces;

public interface IServiceManager
{
    Task<IEnumerable<ServiceDto>> GetAllAsync();
    Task<ServiceDto?> GetByIdAsync(int id);
}
