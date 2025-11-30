using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IdentitySecurityApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProtectedController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetProtectedData()
        {
            var username = User.Identity?.Name;

            return Ok(new { message = $"Hello {username}! This is protected data." });
        }
    }
}
