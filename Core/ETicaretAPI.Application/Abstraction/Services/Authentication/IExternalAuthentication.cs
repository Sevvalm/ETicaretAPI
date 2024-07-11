using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETicaretAPI.Application.Abstraction.Services.Authentication
{
    public interface IExternalAuthentication
    {
        Task<DTOs.Token> GoogleLoginAsync(string IdToken,int accesTokenLifeTime);
       // Task FacebookLoginAsync();


        //dış kaynaktan yapılan girişler
    }
}
