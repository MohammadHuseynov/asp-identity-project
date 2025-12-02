using System.Reflection.Metadata.Ecma335;
using ApplicationService.Dtos.AuthDto;
using ApplicationService.Services.Contracts; // Import the Interface
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity; // Needed only for GetAfterLoginPage
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Model.Models.DomainModels.ApplicationAggregates;

namespace IdentitySecurityApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        // 1. Inject the Service Layer
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
           
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            try
            {
                // This calls your AuthService.cs
                // It will HIT YOUR BREAKPOINT now.
                // It will assign the Role and create the Person.
                var result = await _authService.Register(registerDto);

                return Ok(new
                {
                    message = "User created successfully!",
                    token = result.AccessToken
                });
            }
            catch (Exception ex)
            {
                // Catches errors like "User exists" or "Role missing"
                return BadRequest(new { message = ex.Message });
            }
        }

        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var result = await _authService.Login(loginDto);

            if (result == null)
            {
                return Unauthorized(new { message = "Invalid username or password." });
            }

            return Ok(new
            {
                message = "Login Successful",
                token = result.AccessToken
            });
        }

        [Authorize("Admin, User")]
        [HttpPost]
        public async Task<IActionResult> FullInfo()
        {
            return null;
        }
    }
}