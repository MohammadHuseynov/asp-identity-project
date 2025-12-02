using ApplicationService.Services.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Model.Models.DomainModels.PersonAggregates;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Model.Models;
using Model.Models.Services.Contracts;
using ApplicationService.Dtos.AuthDto;
using Model.Models.DomainModels.ApplicationAggregates;

namespace ApplicationService.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<ApplicationRole> _roleManager;
    private readonly IPersonRepository _personRepository;
    private readonly IdentitySecurityApplicationDb _context; // Required for Transaction
    private readonly IConfiguration _config;

    public AuthService(
        UserManager<ApplicationUser> userManager,
        RoleManager<ApplicationRole> roleManager,
        IPersonRepository personRepository,
        IdentitySecurityApplicationDb context,
        IConfiguration config)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _personRepository = personRepository;
        _context = context;
        _config = config;
    }

    // ==========================================================
    // 1. REGISTER (Sign Up)
    // ==========================================================
    public async Task<TokenDto> Register(RegisterDto dto)
    {
        // We use a Transaction so if "Person" fails, "IdentityUser" is also cancelled.
        using var transaction = await _context.Database.BeginTransactionAsync();
        try
        {
            // 1. Create IdentityUser
            var user = new ApplicationUser { UserName = dto.Username };
            var result = await _userManager.CreateAsync(user, dto.Password);

            if (!result.Succeeded)
                throw new Exception(string.Join(", ", result.Errors.Select(e => e.Description)));

            // 2. Assign "User" Role (This saves to AspNetUserRoles table)
            if (await _roleManager.RoleExistsAsync("User"))
            {
                await _userManager.AddToRoleAsync(user, "User");
            }
            else
            {
                throw new Exception("Role 'User' does not exist in the database. Please run SQL Insert.");
            }

            // 3. Create Person
            var person = new Person
            {
                Id = Guid.NewGuid(),
                FirstName = dto.FirstName,
                LastName = dto.LastName,


            };
            await _personRepository.Insert(person);

            // 4. Save and Commit
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            // 5. Return Token
            return await GenerateJwtToken(user);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    // ==========================================================
    // 2. LOGIN (Sign In)
    // ==========================================================
    public async Task<TokenDto?> Login(LoginDto dto)
    {
        // A. Find User
        var user = await _userManager.FindByNameAsync(dto.Username);
        if (user == null) return null;

        // B. Check Password
        var isPasswordValid = await _userManager.CheckPasswordAsync(user, dto.Password);
        if (!isPasswordValid) return null;

        // C. Generate Token
        return await GenerateJwtToken(user);
    }


    // ==========================================================
    // 3. HELPER: Generate JWT String
    // ==========================================================
    private async Task<TokenDto> GenerateJwtToken(ApplicationUser user)
    {
        // A. Create Claims (The data inside the token)
        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()), // Unique User ID
            new Claim(JwtRegisteredClaimNames.UniqueName, user.UserName!),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()) // Token ID
        };

        // B. FETCH ROLES (Crucial Step!)
        var userRoles = await _userManager.GetRolesAsync(user);

        foreach (var role in userRoles)
        {
            // This puts "role": "User" inside the Token payload
            claims.Add(new Claim(ClaimTypes.Role, role));
        }

        // C. Get Key from appsettings.json
        var keyString = _config["Jwt:Key"];
        if (string.IsNullOrEmpty(keyString)) throw new Exception("JWT Key is missing in config");

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(keyString));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        // D. Create the Token Object
        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.Now.AddMinutes(60), // Token valid for 1 hour
            signingCredentials: creds
        );

        // E. Write Token to String
        var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

        return new TokenDto(tokenString);
    }
}





