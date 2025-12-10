using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Model.Models.DomainModels.OrderAggregates;

namespace Model.Models.Configurations
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(o => o.Id);

            // Now this works:
            builder.HasOne(o => o.User)         // "Order has one User"
                .WithMany(u => u.Orders)      // "User has many Orders"
                .HasForeignKey(o => o.UserId) // "Linked by UserId"
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
