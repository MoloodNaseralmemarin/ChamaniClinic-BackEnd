using ChamaniClinic.Application.DTOs;
using ChamaniClinic.Application.Interfaces;
using ChamaniClinic.Domain.Interfaces;

namespace ChamaniClinic.Application.Services;

public sealed class SiteSettingsManager(ISiteSettingsRepository repository) : ISiteSettingsManager
{
    public async Task<SiteSettingsDto?> GetPublicAsync()
    {
        var settings = (await repository.GetAllAsync()).OrderBy(item => item.Id).FirstOrDefault();
        if (settings is null) return null;

        return new SiteSettingsDto
        {
            ClinicName = settings.ClinicName,
            PhoneNumber = settings.PhoneNumber,
            Address = settings.Address,
            InstagramUrl = settings.InstagramUrl,
            ReceptionSchedule = settings.ReceptionSchedule,
            LogoUrl = settings.LogoUrl,
            FooterImageUrl = settings.FooterImageUrl,
            FooterImageWebpUrl = settings.FooterImageWebpUrl,
            AttributionText = settings.AttributionText,
            HeroDesktopImageUrl = settings.HeroDesktopImageUrl,
            HeroMobileImageUrl = settings.HeroMobileImageUrl,
            DoctorDesktopImageUrl = settings.DoctorDesktopImageUrl,
            DoctorMobileImageUrl = settings.DoctorMobileImageUrl
        };
    }
}
