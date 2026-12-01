using ChamaniClinic.Application.DTOs;
using ChamaniClinic.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChamaniClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CertificatesController : ControllerBase
{
    private readonly ICertificateManager _certificateManager;

    public CertificatesController(ICertificateManager certificateManager)
    {
        _certificateManager = certificateManager;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<CertificateDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<CertificateDto>>> GetAll()
    {
        var certificates = await _certificateManager.GetAllAsync();
        return Ok(certificates);
    }
}
