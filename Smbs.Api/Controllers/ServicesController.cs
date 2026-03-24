using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Smbs.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ServicesController(IMediator mediator) : ControllerBase
    {
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await mediator.Send(new Smbs.Application.Features.MediatR.Queries.Services.GetAllServicesQuery()));
        }
        [HttpGet("GetById{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await mediator.Send(new Smbs.Application.Features.MediatR.Queries.Services.GetByIdServiceQuery(id)));
        }
        [HttpPost("Create")]
        public async Task<IActionResult> Create(Smbs.Application.Features.MediatR.Commands.Services.CreateServiceCommand command)
        {
            return Ok(await mediator.Send(command));
        }
        [HttpPut]
        public async Task<IActionResult> Update(Smbs.Application.Features.MediatR.Commands.Services.UpdateServiceCommand command)
        {
            return Ok(await mediator.Send(command));
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await mediator.Send(new Smbs.Application.Features.MediatR.Commands.Services.DeleteServiceCommand(id)));
        }
    }
}
