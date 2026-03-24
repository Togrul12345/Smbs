using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Smbs.Application.Features.MediatR.Commands.Users;
using Smbs.Application.Features.MediatR.Queries.Users;

namespace Smbs.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController(IMediator mediator) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserCommand command)
        {
            var result = await mediator.Send(command);
            if (result.IsSuccess)
            {
                return Ok(result.Success);
            }
            else
            {
                return BadRequest(result.Error);
            }
        }
        [HttpGet]
        public async Task<IActionResult> GetByUserName(string userName)
        {
            var result = await mediator.Send(new GetUserByUserNameQuery(userName));
            if (result.IsSuccess)
            {
                return Ok(result.Success);
            }
            else
            {
                return BadRequest(result.Error);
            }
        }
    }
}
