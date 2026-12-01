using System.ComponentModel.DataAnnotations;
using ChamaniClinic.Application.DTOs;
using ChamaniClinic.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChamaniClinic.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BlogsController : ControllerBase
{
    private readonly IBlogManager _blogManager;

    public BlogsController(IBlogManager blogManager)
    {
        _blogManager = blogManager;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<BlogDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<BlogDto>>> GetAll()
    {
        var blogs = await _blogManager.GetAllAsync();
        return Ok(blogs);
    }

    [HttpGet("paged")]
    [ProducesResponseType(typeof(PagedResultDto<BlogDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResultDto<BlogDto>>> GetPaged(
        [FromQuery, Range(1, 1_000_000)] int page = 1,
        [FromQuery, Range(1, 50)] int pageSize = 10)
    {
        var result = await _blogManager.GetPagedAsync(page, pageSize);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(BlogDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BlogDto>> GetById(
        [FromRoute, Range(1, int.MaxValue)] int id)
    {
        var blog = await _blogManager.GetByIdAsync(id);
        return blog is null ? NotFound() : Ok(blog);
    }
}
