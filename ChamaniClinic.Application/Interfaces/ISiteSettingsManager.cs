using ChamaniClinic.Application.DTOs;

namespace ChamaniClinic.Application.Interfaces;

public interface ISiteSettingsManager
{
    Task<SiteSettingsDto?> GetPublicAsync();
}
