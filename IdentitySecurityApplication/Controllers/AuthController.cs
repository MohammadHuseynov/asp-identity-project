using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ApplicationService.Dtos.AuthDto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Model.Models.DomainModels.ApplicationAggregates;

namespace IdentitySecurityApplication.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _appUser;
        private readonly IConfiguration _configuration;

        public AuthController(UserManager<ApplicationUser> appUser, IConfiguration configuration)
        {
            _appUser = appUser;
            _configuration = configuration;
        }




        //http://localhost:5159/api/auth/register
        //{
        //     "UserName" : "Admin",
        //     "Password" : "_Admin$1234"
        // }
        
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            //if ()
            //{
            //    return BadRequest(new
            //    {
            //        message = "Request body is missing. Please provide your registration details in JSON format.",
            //        example = new
            //        {
            //            username = "yourUsername",
            //            password = "yourPassword",
            //            email = "youremail@example.com"
            //        }
            //    });
            //}

            
            var userExists = await _appUser.FindByNameAsync(registerDto.Username);
            if (userExists != null)
                return BadRequest("User already exists!");

            ApplicationUser user = new()
            {
               
                UserName = registerDto.Username
                // Do not set the PasswordHash here. CreateAsync will handle it.
            };

            var result = await _appUser.CreateAsync(user, registerDto.Password);
            if (!result.Succeeded)
            {
                return BadRequest(new { message = "User creation failed!", errors = result.Errors });
            }

            return Ok(new { message = "User created successfully!" });


        }


        [AllowAnonymous]
        [HttpPost("Login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var user = await _appUser.FindByNameAsync(loginDto.Username);

            if (user != null && await _appUser.CheckPasswordAsync(user, loginDto.Password))
            {
                var authClaims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, user.UserName),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                   
                    //new Claim(ClaimTypes.Role, user.Role),
                    // Add any other claims, like user roles
                };

                var userRoles = await _appUser.GetRolesAsync(user);

                foreach (var userRole in userRoles)
                {
                    // This adds "role": "Admin" to the JWT
                    authClaims.Add(new Claim(ClaimTypes.Role, userRole));
                }


                var token = GenerateJwtToken(authClaims);
                var tokenAlg = token.SignatureAlgorithm;
                var tokenSecret = token.SecurityKey;



                //alg = HS256
                return Ok(new
                {
                    token = new JwtSecurityTokenHandler().WriteToken(token),
                    tokenalg = tokenAlg,
                    tokensecret = tokenSecret,
                    expiration = token.ValidTo,
                    message = $"hello {loginDto.Username}. now you have accessed to our hidden api, url is: http://localhost:5159/api/auth/GetAfterLoginPage"   

                });

            }

            return Ok(new
            {
                message = $"Invalid username or password."
            });

        }



        [Authorize]
        [HttpGet("GetAfterLoginPage")]
        public async Task<IActionResult> GetAfterLoginPage()
        {

            var userList = await _appUser.Users.AsNoTracking().ToListAsync();

            List<string> usernames = new List<string>();
            foreach (var user in userList)
            {
                usernames.Add(user.UserName);
            }

            var currentUser = User.Identity?.Name;

            //return Ok(new 
            //{$"hello {userName}. welcome to our after login page, you can see some options you couldn't see before! these are the all users who have registered to our api:{usernames} ");

            return Ok(new
            {
                message = $"hello {currentUser}. welcome to our after login page, you can see some options you couldn't see before! these are the all users who have registered to our api",
                registeredUsers = usernames,

                dingDong = _appUser.Users.ToListAsync()


            });



            //return Ok(new
            //{
            //    message = $"Hello {currentUser}. Welcome to our after-login page!",
            //    registeredUsers = usernames
            //});

        }



        private JwtSecurityToken GenerateJwtToken(List<Claim> authClaims)
        {
            var authSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])
            );

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],      //who issued the token (mostly the configuration)
                audience: _configuration["Jwt:Audience"], //who is using the token
                expires: DateTime.Now.AddHours(3),
                claims: authClaims,
                signingCredentials: new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256)
            );

            return token;
        }

    }
}

