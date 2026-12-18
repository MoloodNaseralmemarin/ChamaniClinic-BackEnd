using ChamaniClinic.Domain.Common;

namespace ChamaniClinic.Domain.Entities.SiteSettings;

public sealed class SiteSettings : BaseEntity
{
    public string ClinicName { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string InstagramUrl { get; set; } = string.Empty;
    public string ReceptionSchedule { get; set; } = string.Empty;
    public string LogoUrl { get; set; } = string.Empty;
    public string FooterImageUrl { get; set; } = string.Empty;
    public string FooterImageWebpUrl { get; set; } = string.Empty;
    public string AttributionText { get; set; } = string.Empty;
    public string HeroDesktopImageUrl { get; set; } = string.Empty;
    public string HeroMobileImageUrl { get; set; } = string.Empty;
    public string DoctorDesktopImageUrl { get; set; } = string.Empty;
    public string DoctorMobileImageUrl { get; set; } = string.Empty;
}
