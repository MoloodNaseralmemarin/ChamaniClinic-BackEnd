using ChamaniClinic.Application.DTOs;
using ChamaniClinic.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChamaniClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class SiteSettingsController(ISiteSettingsManager manager) : ControllerBase
{
    [HttpGet("public")]
    [ProducesResponseType(typeof(SiteSettingsDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SiteSettingsDto>> GetPublic()
    {
        var settings = await manager.GetPublicAsync();
        return settings is null ? NotFound() : Ok(settings);
    }
}
