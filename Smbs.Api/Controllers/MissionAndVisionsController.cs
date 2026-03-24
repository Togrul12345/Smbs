using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Smbs.Application.Features.MediatR.Commands.MissionAndVisions;
using Smbs.Application.Features.MediatR.Queries.MissionAndVisions;

namespace Smbs.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MissionAndVisionsController(IMediator mediator) : ControllerBase
    {
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await mediator.Send(new GetAllMissionAndVisionQuery()));
        }
        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> getById(int id)
        {
            return Ok(await mediator.Send( new GetByIdMissionAndVisionQuery(id)));
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMissionAndVisionCommand command)
        {
            return Ok(await mediator.Send(command));
        }
        [HttpPut]
        public async Task<IActionResult> Update(UpdateMissionAndVisionCommand command)
        {
            return Ok(await mediator.Send(command));
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await mediator.Send(new DeleteMissionAndVisionCommand(id)));
        }
    }
}
