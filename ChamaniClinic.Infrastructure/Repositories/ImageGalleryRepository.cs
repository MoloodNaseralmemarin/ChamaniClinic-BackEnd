using ChamaniClinic.Domain.Entities.ImageGallery;
using ChamaniClinic.Domain.Interfaces;
using ChamaniClinic.Infrastructure.DBContext;

namespace ChamaniClinic.Infrastructure.Repositories;

public sealed class ImageGalleryRepository(ChamaniClinicDBContext context)
    : GenericRepository<ImageGalleryItem>(context), IImageGalleryRepository
{
}
