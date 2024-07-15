using MediatR;
using ETicaretAPI.Application.DTOs;
using Microsoft.AspNetCore.Identity;
using ETicaretAPI.Application.Exceptions;
using ETicaretAPI.Application.Abstraction.Token;
using ETicaretAPI.Application.Abstraction.Services;

namespace ETicaretAPI.Application.Features.Commands.AppUser.LoginUser
{
    public class LoginUserCommandHandler : IRequestHandler<LoginUserCommandRequest, LoginUserCommandResponse>
    {
        readonly IAuthService _authService;

        public LoginUserCommandHandler(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<LoginUserCommandResponse> Handle(LoginUserCommandRequest request, CancellationToken cancellationToken)
        {
          var token= await _authService.LoginAsync(request.UserNameOrEmail, request.Password,900);

            return new LoginUserSuccessCommandResponse()
           {
              Token=token,
           };
        }
    }
   
}
