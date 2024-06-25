using ETicaretAPI.Application.Abstraction.Token;
using ETicaretAPI.Application.DTOs;
using ETicaretAPI.Application.Exceptions;
using MediatR;
using Microsoft.AspNetCore.Identity;

namespace ETicaretAPI.Application.Features.Commands.AppUser.CreateUser
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommandRequest, CreateUserCommandResponse>
    {
        readonly UserManager<Domain.Entities.Identity.AppUser> _usermanager;

        public CreateUserCommandHandler(UserManager<Domain.Entities.Identity.AppUser> usermanager, ITokenHandler tokenHandler)
        {
            _usermanager = usermanager;
        }

        public async Task<CreateUserCommandResponse> Handle(CreateUserCommandRequest request, CancellationToken cancellationToken)
        {
          IdentityResult result =  await _usermanager.CreateAsync(new()
            {
                Id = Guid.NewGuid().ToString(),
                NameSurname = request.NameSurName,
                UserName = request.UserName,
                Email = request.Email,
            }, request.Password);


            CreateUserCommandResponse response = new () { Succeeded = result.Succeeded};
            if (result.Succeeded)
            {
                response.Message = "Kullanıcı başarıyla eklenmiştir!";
            }
            else
            {
                foreach(var error in result.Errors)
                {
                    response.Message += $"{error.Code}- {error.Description }\n";
                }
            }
           
            return response;
        }
    }
}
