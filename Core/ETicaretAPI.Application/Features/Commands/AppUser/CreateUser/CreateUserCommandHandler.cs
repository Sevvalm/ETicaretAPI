using MediatR;
using ETicaretAPI.Application.DTOs.User;
using ETicaretAPI.Application.Abstraction.Services;

namespace ETicaretAPI.Application.Features.Commands.AppUser.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommandRequest, CreateUserCommandResponse>
    {
        readonly IUserService _userservice;

        public CreateUserCommandHandler(IUserService userservice)
        {
            _userservice = userservice;
        }

        public async Task<CreateUserCommandResponse> Handle(CreateUserCommandRequest request, CancellationToken cancellationToken)
        {
           CreateUserResponse response = await _userservice.CreatUser(new()
            {
                NameSurName = request.NameSurName,
                UserName = request.UserName,
                Email = request.Email,
                Password = request.Password,
                PasswordConfirm = request.PasswordConfirm,
            });
            
            return new()
            {
                Message=response.Message,
                Succeeded=response.Succeeded,
            };
        }
    }
}
