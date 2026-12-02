using ChamaniClinic.Application.DTOs;

namespace ChamaniClinic.Application.Interfaces;

public interface IImageGalleryManager
{
    Task<IReadOnlyList<ImageGalleryDto>> GetAllAsync();
}
