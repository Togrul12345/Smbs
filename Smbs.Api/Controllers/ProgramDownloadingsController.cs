using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Smbs.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProgramDownloadingsController(IMediator mediator) : ControllerBase
    {
        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await mediator.Send(new Smbs.Application.Features.MediatR.Queries.ProgramDownloadings.GetAllProgramDownloadingQuery()));
        }
        [HttpGet("GetById{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await mediator.Send(new Smbs.Application.Features.MediatR.Queries.ProgramDownloadings.GetByIdProgramDownloadingQuery(id)));
        }
        [HttpPost("Create")]
        public async Task<IActionResult> Create(Smbs.Application.Features.MediatR.Commands.ProgramDownloadings.CreateProgramDownloadingCommand command)
        {
            return Ok(await mediator.Send(command));
        }
        [HttpPut]
        public async Task<IActionResult> Update(Smbs.Application.Features.MediatR.Commands.ProgramDownloadings.UpdateProgramDownloadingCommand command)
        {
            return Ok(await mediator.Send(command));
        }
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await mediator.Send(new Smbs.Application.Features.MediatR.Commands.ProgramDownloadings.DeleteProgramDownloadingCommand(id)));
        }
    }
}
