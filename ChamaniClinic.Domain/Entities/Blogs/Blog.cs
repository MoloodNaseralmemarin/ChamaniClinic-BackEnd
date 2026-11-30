using ChamaniClinic.Domain.Common;

namespace ChamaniClinic.Domain.Entities.Blogs;

public class Blog : BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string ShortDescription { get; set; } = string.Empty;
    public string FullDescription { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
}
