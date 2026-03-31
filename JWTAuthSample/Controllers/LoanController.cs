using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JWTAuthSample.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoanController : Controller
    {
        [Authorize]
        [HttpGet()]
        public IActionResult GetLoan()
        {
            return Ok(new { LoanId = 123, Amount = 1000, Status = "Approved"});
        }

        [AllowAnonymous]
        [HttpGet("public")]
        public IActionResult GetPublicInfo()
        {
            return Ok("This is public..");
        }
    }
}
