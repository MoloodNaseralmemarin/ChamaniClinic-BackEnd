using ChamaniClinic.Application.DTOs;
using ChamaniClinic.Application.Interfaces;
using ChamaniClinic.Domain.Entities.Services;
using ChamaniClinic.Domain.Interfaces;

namespace ChamaniClinic.Application.Services;

public sealed class ServiceManager(IServiceRepository repository) : IServiceManager
{
    public async Task<IEnumerable<ServiceDto>> GetAllAsync()
    {
        var items = await repository.GetAllAsync();
        return items.Select(Map).ToArray();
    }

    public async Task<ServiceDto?> GetByIdAsync(int id)
    {
        if (id <= 0) return null;
        var item = await repository.GetByIdAsync(id);
        return item is null ? null : Map(item);
    }

    private static ServiceDto Map(Service item) => new()
    {
        Id = item.Id,
        Title = item.Title,
        Description = item.Description
    };
}
