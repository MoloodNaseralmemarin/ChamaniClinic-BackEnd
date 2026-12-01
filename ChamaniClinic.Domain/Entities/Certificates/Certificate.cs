using ChamaniClinic.Domain.Common;

namespace ChamaniClinic.Domain.Entities.Certificates;

public class Certificate : BaseEntity
{
    public string ImageUrl { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
}
