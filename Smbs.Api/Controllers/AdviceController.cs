using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Smbs.Application.Features.MediatR.Commands.Advice;
using Smbs.Application.Features.MediatR.Queries.Advice;
using Smbs.Domain.Results;
using System.Threading.Tasks;

namespace Smbs.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdviceController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdviceController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet("GetAll")]
        public async Task<IActionResult> Get()
        {
            return Ok(await _mediator.Send(new GetAllAdviceQuery()));
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _mediator.Send(new GetByIdAdviceQuery(id)));
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateAdviceCommand command)
        {
            return Ok(await _mediator.Send(command));
        }
        [HttpPut]
        public async Task<IActionResult> Update(UpdateAdviceCommand command)
        {
            return Ok(await _mediator.Send(command));
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAdvice(int id)
        {
            var command = new DeleteAdviceCommand { AdviceId = id };
            var result = await _mediator.Send(command);

            if (result.IsSuccess)
            {
                return Ok(result.Success);
            }

            return StatusCode(result.Error.StatusCode, result.Error.Message);
        }
    }
}