using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Model.Models.DomainModels.ApplicationAggregates;
using Model.Models.DomainModels.ProductAggregates;

namespace Model.Models
{
    public class IdentitySecurityApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public IdentitySecurityApplicationDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Product> Product { get; set; }    
    }
}
