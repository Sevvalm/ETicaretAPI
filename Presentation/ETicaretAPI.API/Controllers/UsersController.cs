using MediatR;
using Microsoft.AspNetCore.Mvc;
using ETicaretAPI.Application.Features.Commands.AppUser.LoginUser;
using ETicaretAPI.Application.Features.Commands.AppUser.CreateUser;
using ETicaretAPI.Application.Features.Commands.AppUser.GoogleLogin;

namespace ETicaretAPI.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        readonly IMediator _mediator;

        public UsersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> CreatUser(CreateUserCommandRequest createUserCommandRequest)
        {
          CreateUserCommandResponse response = await _mediator.Send(createUserCommandRequest);
            return Ok(response);
        }   
    }
}