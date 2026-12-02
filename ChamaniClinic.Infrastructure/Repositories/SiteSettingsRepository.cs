using ChamaniClinic.Domain.Entities.SiteSettings;
using ChamaniClinic.Domain.Interfaces;
using ChamaniClinic.Infrastructure.DBContext;

namespace ChamaniClinic.Infrastructure.Repositories;

public sealed class SiteSettingsRepository(ChamaniClinicDBContext context)
    : GenericRepository<SiteSettings>(context), ISiteSettingsRepository
{
}
