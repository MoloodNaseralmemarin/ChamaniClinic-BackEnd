using ChamaniClinic.Application.DTOs;

namespace ChamaniClinic.Application.Interfaces;

public interface ICertificateManager
{
    Task<IEnumerable<CertificateDto>> GetAllAsync();
}
