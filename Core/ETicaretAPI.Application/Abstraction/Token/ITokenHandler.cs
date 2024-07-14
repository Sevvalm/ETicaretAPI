using ETicaretAPI.Domain.Entities.Identity;

namespace ETicaretAPI.Application.Abstraction.Token
{
    public interface ITokenHandler
    {
        DTOs.Token CreateAccessToken(int second,AppUser user);
        string CreateRefreshToken();
    }
}
