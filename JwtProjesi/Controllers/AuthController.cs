using JwtProjesi.Models; // Az önce açtığımız modelin yolu
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace JwtProjesi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        // appsettings.json dosyasını okumak için gereken araç
        private readonly IConfiguration _configuration;

        public AuthController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Kullanıcı giriş yapmak için buraya (POST işlemi ile) istek atacak
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginModel model)
        {
            // 1. KİMLİK KONTROLÜ (Gerçek projede burası veritabanından kontrol edilir)
            // Hoca şimdilik sadece "admin" ve "1234" yazanları içeri alıyor.
            if (model.Username != "admin" || model.Password != "1234")
            {
                return Unauthorized(); // Yanlışsa kapıdan kov (401 Unauthorized Hatası)
            }

            // 2. ŞİFRELEME HAZIRLIĞI
            var jwtSettings = _configuration.GetSection("Jwt");
            // appsettings.json'daki o uzun parolamızı alıp dijital anahtara çeviriyoruz
            var key = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSettings["Key"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            // 3. YAKA KARTINA YAZILACAK BİLGİLER (Claims)
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, model.Username),
                new Claim(ClaimTypes.Role, "Admin") // Bu kişiye Admin yetkisi verdik
            };

            // 4. TOKEN (YAKA KARTI) ÜRETİMİ
            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(double.Parse(jwtSettings["ExpiresInMinutes"])),
                signingCredentials: creds
            );

            // 5. ÜRETİLEN KARTI KULLANICIYA TESLİM ETME
            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token)
            });
        }
    }
}
