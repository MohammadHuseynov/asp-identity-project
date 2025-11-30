using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace IdentitySecurityApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RootController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetRoot()
        {
            // Why? We return a simple JSON object that acts as a guide.
            // It tells the API consumer the key actions available and where to find them.
            var links = new
            {
                message = "Welcome! Please register or login to get an access token.",

                // This 'links' object follows a common hypermedia format
                links = new[]
                {
                    new {
                        rel = "login", // "rel" describes the relationship or action
                        href = Url.Action("Login", "Auth"), // Generates URL to AuthController's Login method
                        method = "POST"
                    },
                    new {
                        rel = "register",
                        href = Url.Action("Register", "Auth"), // Generates URL to AuthController's Register method
                        method = "POST"
                    },
                  
                }
            };

            return Ok(links);
        }
    }
}
