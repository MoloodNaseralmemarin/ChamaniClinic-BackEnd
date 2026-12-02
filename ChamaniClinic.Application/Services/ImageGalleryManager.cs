using ChamaniClinic.Application.DTOs;
using ChamaniClinic.Application.Interfaces;
using ChamaniClinic.Domain.Interfaces;

namespace ChamaniClinic.Application.Services;

public sealed class ImageGalleryManager(IImageGalleryRepository repository) : IImageGalleryManager
{
    public async Task<IReadOnlyList<ImageGalleryDto>> GetAllAsync()
    {
        var items = await repository.GetAllAsync();
        return items.OrderBy(item => item.Id)
            .Select(item => new ImageGalleryDto
            {
                Id = item.Id,
                ImageUrl = item.ImageUrl,
                Title = item.Title
            })
            .ToArray();
    }
}
