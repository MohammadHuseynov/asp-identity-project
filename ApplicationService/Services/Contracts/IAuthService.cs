using ApplicationService.Dtos.AuthDto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationService.Services.Contracts
{
    public interface IAuthService
    {
        // Returns a Token if successful
        Task<TokenDto> Register(RegisterDto dto);

        // Returns a Token if successful, or null if login fails
        Task<TokenDto?> Login(LoginDto dto);
    }
}
