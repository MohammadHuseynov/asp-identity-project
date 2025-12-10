using Model.Models.DomainModels.ProductAggregates;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model.Models.DomainModels.OrderAggregates
{
    public class OrderDetail
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // Link to the Parent Order
        public Guid OrderId { get; set; }
        public Order Order { get; set; }

        // Link to the Product
        public Guid ProductId { get; set; }
        public Product Product { get; set; }

        public decimal UnitPrice { get; set; } // Price at the time of purchase
        public int Quantity { get; set; }
    }
}
