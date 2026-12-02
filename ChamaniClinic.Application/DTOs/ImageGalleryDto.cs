namespace ChamaniClinic.Application.DTOs;

public sealed class ImageGalleryDto
{
    public int Id { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
}
