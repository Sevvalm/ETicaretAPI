using ETicaretAPI.Application.DTOs.Configuration;

namespace ETicaretAPI.Application.Abstraction.Services.Configuration
{
    public interface IApplicationService
    {
        List<Menu> GetAuthorizeDefinitionEndpoints(Type type);
    }
}
