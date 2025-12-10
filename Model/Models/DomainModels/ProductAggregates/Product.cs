using Model.Models.DomainModels.ApplicationAggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Models.DomainModels.ProductAggregates
{
    public class Product
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public decimal UnitPrice { get; set; }

        // This ID can belong to an Admin OR a Regular User. 
        // The database doesn't care about Roles here, only IDs.
        public Guid CreatedByUserId { get; set; }

        // Navigation Property
        public virtual ApplicationUser CreatedBy { get; set; }


    }
}
