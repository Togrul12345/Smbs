using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Smbs.Application.Features.MediatR.Commands.Messages;
using Smbs.Application.Features.MediatR.Queries.Messages;

namespace Smbs.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MessagesController(IMediator mediator) : ControllerBase
    {
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await mediator.Send(new GetAllMessageQuery()));
        }
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await mediator.Send(new GetByIdMessageQuery(id)));
        }
        [HttpPut]
        public async Task<IActionResult> Update(UpdateMessageCommand command)
        {
            return Ok(await mediator.Send(command));
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMessageCommand command)
        {
            return Ok(await mediator.Send(command));
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await mediator.Send(new DeleteMessageCommand(id)));
        }
    }
}
