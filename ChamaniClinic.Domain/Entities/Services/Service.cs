using ChamaniClinic.Domain.Common;

namespace ChamaniClinic.Domain.Entities.Services;

public class Service : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
