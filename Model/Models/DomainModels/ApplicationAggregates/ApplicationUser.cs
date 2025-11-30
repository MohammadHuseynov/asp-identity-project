using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace Model.Models.DomainModels.ApplicationAggregates
{
    //Its Commonly to use ApplicationUser, and it's not a fixed name you can choose any other name for it 
    //Child Class to Inherits from Identity User
    public class ApplicationUser : IdentityUser<Guid>
    {
    }
}
