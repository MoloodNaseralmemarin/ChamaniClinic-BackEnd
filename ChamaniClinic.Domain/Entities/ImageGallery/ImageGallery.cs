using ChamaniClinic.Domain.Common;

namespace ChamaniClinic.Domain.Entities.ImageGallery;

public sealed class ImageGalleryItem : BaseEntity
{
    public string ImageUrl { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
}
