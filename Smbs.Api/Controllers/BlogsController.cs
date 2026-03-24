using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Smbs.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BlogsController(IMediator mediator) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var value = await mediator.Send(new Smbs.Application.Features.MediatR.Queries.Blogs.GetAllBlogsQuery());
            return Ok(value);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var value = await mediator.Send(new Smbs.Application.Features.MediatR.Queries.Blogs.GetByIdBlogQuery { Id = id });
            return Ok(value);
        }
        [HttpPost]
        public async Task<IActionResult> Create(Smbs.Application.Features.MediatR.Commands.Blogs.CreateBlogCommand command)
        {
            var value = await mediator.Send(command);
            return Ok(value);
        }
        [HttpPut]
        public async Task<IActionResult> Update(Smbs.Application.Features.MediatR.Commands.Blogs.UpdateBlogCommand command)
        {
            var value = await mediator.Send(command);
            return Ok(value);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var value = await mediator.Send(new Smbs.Application.Features.MediatR.Commands.Blogs.DeleteBlogCommand { Id = id });
            return Ok(value);
        }
    }
}