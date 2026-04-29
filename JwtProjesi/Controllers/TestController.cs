using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JwtProjesi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestController : ControllerBase
    {
        // 1. KAPISINDA KORUMA OLAN ODA (Token Şart!)
        [Authorize]
        [HttpGet("secure")]
        public IActionResult GetSecureData()
        {
            return Ok(new { message = "Tebrikler! JWT ile erişilen güvenli veriye ulaştınız!" });
        }

        // 2. HERKESE AÇIK ODA (Token İstemez)
        [HttpGet("public")]
        public IActionResult GetPublicData()
        {
            return Ok(new { message = "Herkese açık veri. Buraya herkes girebilir." });
        }
    }
}