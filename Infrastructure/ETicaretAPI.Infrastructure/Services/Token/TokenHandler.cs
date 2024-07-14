using Serilog;
using System.Text;
using System.Security.Claims;
using System.Security.Cryptography;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.Extensions.Configuration;
using ETicaretAPI.Domain.Entities.Identity;
using ETicaretAPI.Application.Abstraction.Token;

namespace ETicaretAPI.Infrastructure.Services.Token
{
    public class TokenHandler : ITokenHandler
    {
        readonly IConfiguration _configuration;
       

        public TokenHandler(IConfiguration configuration)
        {
            _configuration = configuration;
            
        }

        public Application.DTOs.Token CreateAccessToken(int second,AppUser user)
        {
            Application.DTOs.Token token = new();

            //securtiykey'in simetriğiini alıyoruz
            SymmetricSecurityKey securityKey = new(Encoding.UTF8.GetBytes(_configuration["Token:SecurityKey"]));

            //şifrelenmiş kimliği oluşturuyoruz
            SigningCredentials signingCredentials = new(securityKey, SecurityAlgorithms.HmacSha256);

            //oluşturlacak token'ın ayarlarını veriyoruz
            token.Expiration = DateTime.Now.AddSeconds(second);
            JwtSecurityToken SecurityToken = new(
                issuer: _configuration["Token:Issure"],
                audience: _configuration["Token:Audience"],
                expires: token.Expiration,
                notBefore: DateTime.Now,
                signingCredentials: signingCredentials,
                claims: new List<Claim> { new(ClaimTypes.Name, user.UserName) }
                );
            //token oluştur
            JwtSecurityTokenHandler tokenHandler = new();
            token.AccessToken = tokenHandler.WriteToken(SecurityToken);

            //refreshToken oluştur
            token.RefreshToken = CreateRefreshToken();

            //Loglama işlemi
            Log.ForContext("user_name", user.UserName).Information("Access token created for user: {UserName}", user.UserName);

            return token;
        }
        public string CreateRefreshToken()
        {
            byte[] number = new byte[32];
            using RandomNumberGenerator random = RandomNumberGenerator.Create();
            random.GetBytes(number);
            return Convert.ToBase64String(number);

        }
    }
}
