using Model.Models.DomainModels.ApplicationAggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Models.DomainModels.OrderAggregates
{
    public class Order
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // The Foreign Key
        public Guid UserId { get; set; }

        // --- ADD THIS PROPERTY ---
        // This is the "Navigation Property" that the error is looking for.
        public virtual ApplicationUser User { get; set; }
        // -------------------------

        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public virtual ICollection<OrderDetail> OrderDetails { get; set; } = new List<OrderDetail>();

    }
}
