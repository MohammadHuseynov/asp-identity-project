using Microsoft.AspNetCore.Identity;
using Model.Models.DomainModels.OrderAggregates;
using Model.Models.DomainModels.PersonAggregates;
using Model.Models.DomainModels.ProductAggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Models.DomainModels.ApplicationAggregates
{
    //Its Commonly to use ApplicationUser, and it's not a fixed name you can choose any other name for it 
    //Child Class to Inherits from Identity User
    public class ApplicationUser : IdentityUser<Guid>
    {
        public virtual Person? Person { get; set; }
        public virtual ICollection<Product> Products { get; set; }

        // --- ADD THIS IF MISSING ---
        public virtual ICollection<Order> Orders { get; set; }
    }
}
