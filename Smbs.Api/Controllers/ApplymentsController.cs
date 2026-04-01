using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Smbs.Application.Features.MediatR.Commands.Applyments;
using Smbs.Application.Features.MediatR.Queries.Applyments;
using Smbs.Application.Features.MediatR.Results.Applyments;
using Smbs.Domain;
using Smbs.Domain.Results;

namespace Smbs.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ApplymentsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ApplymentsController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost]
        [ProducesResponseType(typeof(IResult<DomainSuccess<CreateApplymentResult>, DomainError>), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        public async Task<IActionResult> Create(CreateApplymentCommand command)
        {
            return Ok(await _mediator.Send(command));
        }
        [HttpGet]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IResult<DomainSuccess<List<GetApplymentByIdResult>>, DomainError>), 200)]

        public async Task<IActionResult> GetAll()
        {
            return Ok(await _mediator.Send(new GetApplymentsQuery()));
        }
        [HttpGet("GetById")]
        [AllowAnonymous]
        [ProducesResponseType(typeof(IResult<DomainSuccess<GetApplymentByIdResult>, DomainError>), 200)]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _mediator.Send(new GetApplymentByIdQuery(id)));
        }
        [HttpPut]
        [ProducesResponseType(typeof(IResult<DomainSuccess<UpdateApplymentResult>, DomainError>), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        public async Task<IActionResult> Update(UpdateApplymentCommand command)
        {
            return Ok(await _mediator.Send(command));
        }
        [HttpDelete]
        [ProducesResponseType(typeof(IResult<DomainSuccess<int>, DomainError>), 200)]
        public async Task<IActionResult> Delete(int id)
        {
            return Ok(await _mediator.Send(new DeleteApplymentCommand(id)));
        }
    }
}