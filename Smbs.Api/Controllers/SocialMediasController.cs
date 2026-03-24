using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Smbs.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SocialMediasController(IMediator mediator) : ControllerBase
    {
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await mediator.Send(new Smbs.Application.Features.MediatR.Queries.SocialMedias.GetAllSocialMediasQuery()));
        }
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await mediator.Send(new Smbs.Application.Features.MediatR.Queries.SocialMedias.GetByIdSocialMediaQuery(id)));
        }
        [HttpPost("Create")]
        public async Task<IActionResult> Create(Smbs.Application.Features.MediatR.Commands.SocialMedias.CreateSocialMediaCommand command)
        {
            return Ok(await mediator.Send(command));
        }
        [HttpPut("Update")]
        public async Task<IActionResult> Update(Smbs.Application.Features.MediatR.Commands.SocialMedias.UpdateSocialMediaCommand command)
        {
            return Ok(await mediator.Send(command));
        }
        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await mediator.Send(new Smbs.Application.Features.MediatR.Commands.SocialMedias.DeleteSocialMediaCommand(id)));
        }
    }
}
