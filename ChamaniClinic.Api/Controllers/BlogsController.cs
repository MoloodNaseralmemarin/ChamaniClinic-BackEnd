using ChamaniClinic.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ChamaniClinic.APi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BlogsController : ControllerBase
    {
        private readonly IBlogManager _blogManager;

        public BlogsController(IBlogManager blogManager)
        {
            _blogManager = blogManager;
        }

        [HttpGet]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var blogs = await _blogManager.GetAllAsync();
            return Ok(blogs);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(int id)
        {
            if (id <= 0)
                return NotFound();

            var blog = await _blogManager.GetByIdAsync(id);
            return blog is null ? NotFound() : Ok(blog);
        }
    }
}
