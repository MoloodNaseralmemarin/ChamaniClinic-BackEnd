using ChamaniClinic.Application.DTOs;
using ChamaniClinic.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChamaniClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ImageGalleryController(IImageGalleryManager manager) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ImageGalleryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ImageGalleryDto>>> GetAll()
        => Ok(await manager.GetAllAsync());
}
