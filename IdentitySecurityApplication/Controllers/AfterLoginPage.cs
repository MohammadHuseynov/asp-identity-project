using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IdentitySecurityApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AfterLoginPage : ControllerBase
    {

        [Route("GetAfterLoginPage")]
        public async Task<IActionResult> GetAfterLoginPage()
        {
            var username = User.Identity?.Name;
            return Ok(new { message = $"Hello {username}! Welcome to the after login page." });
        }
    }
}
