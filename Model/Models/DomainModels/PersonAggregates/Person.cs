using Model.Models.DomainModels.ApplicationAggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Models.DomainModels.PersonAggregates
{
    public class Person
    {
        public Guid Id { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }

        // Navigation Property (The Link)
        public virtual ApplicationUser User { get; set; }
        // Add this property to fix CS1061
        public Guid IdentityUserId { get; set; }
    }
}
