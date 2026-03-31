using JWTAuthSample.Models;
using JWTAuthSample.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;

namespace JWTAuthSample.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthenticateController : Controller
    {
        JWTAuthService _tokenSvc;
        public AuthenticateController(JWTAuthService tokenSvc)
        {
            _tokenSvc = tokenSvc;
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] JWTAuthenticateInfo user)
        {
            if (user.UserName == "Admin" && user.Password == "Password")
            {
                var token = _tokenSvc.GenerateToken(user.UserName);
                return Ok(new { token });
            }
            return Unauthorized("Invalid Credentials..");
        }
    }
}
