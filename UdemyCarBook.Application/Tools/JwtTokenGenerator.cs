using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBook.Application.Dtos;
using UdemyCarBook.Application.Features.Mediator.Results.AppUserResults;

namespace UdemyCarBook.Application.Tools
{
    public class JwtTokenGenerator
    {
        public static TokenResponseDto GenerateToken(GetCheckAppUserQueryResult result)
        {
            var claims = new List<Claim>();//Claim: Kullanıcı ile ilgili bilgileri tutar.

            if (!string.IsNullOrWhiteSpace(result.Role))//Kullanıcının rolü boş değilse
                claims.Add(new Claim(ClaimTypes.Role, result.Role));//ClaimTypes.Role: Kullanıcının rolünü tutar.

            claims.Add(new Claim(ClaimTypes.NameIdentifier,result.Id.ToString()));//ClaimTypes.NameIdentifier: Kullanıcının Id'sini tutar.

            if (!string.IsNullOrWhiteSpace(result.Username))//Kullanıcının kullanıcı adı boş değilse
                claims.Add(new Claim("Username",result.Username));//"Username": Kullanıcının kullanıcı adını tutar.

            var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtTokenDefaults.Key));//SymmetricSecurityKey: Anahtarın simetrik olduğunu belirtir.

            var signinCredentials=new SigningCredentials(key,SecurityAlgorithms.HmacSha256);//SigningCredentials: Anahtar ve algoritmayı belirtir.

            var expireDate = DateTime.UtcNow.AddDays(JwtTokenDefaults.Expire);//Token'ın geçerlilik süresi

            JwtSecurityToken token = new JwtSecurityToken(issuer: JwtTokenDefaults.ValidIssuer, audience: JwtTokenDefaults.ValidAudience, claims: claims, notBefore: DateTime.UtcNow, expires: expireDate, signingCredentials: signinCredentials);//JwtSecurityToken: JWT token'ı oluşturur.

            JwtSecurityTokenHandler tokenHandler = new JwtSecurityTokenHandler();//JwtSecurityTokenHandler: JWT token'ı işlemek için kullanılır.

            return new TokenResponseDto(tokenHandler.WriteToken(token), expireDate);//TokenResponseDto: Token ve geçerlilik süresini döner.
        }
    }
}
