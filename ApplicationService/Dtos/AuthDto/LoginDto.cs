using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationService.Dtos.AuthDto
{
    public class LoginDto
    {

        public Guid Id { get; set; }


        [Required]
        public string? Username { get; set; }

        [Required]
        public string? Password { get; set; }
    }
}
