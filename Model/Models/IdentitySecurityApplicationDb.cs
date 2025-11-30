using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Model.Models.DomainModels.ApplicationAggregates;
using Model.Models.DomainModels.PersonAggregates;
using Model.Models.DomainModels.ProductAggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Models
{
    public class IdentitySecurityApplicationDb : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    {
        public IdentitySecurityApplicationDb(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Product> Product { get; set; }

        public DbSet<Person> Person { get; set; }

    }
}
