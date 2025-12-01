using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Store.Domain.Entities.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store.Persistence.Data.Configuration.OrderConfig
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Orders");

            builder.OwnsOne(o => o.ShipToAddress);
            builder.OwnsOne(o => o.ShipToAddress);
            builder.HasOne(o => o.DeliveryMethod).WithMany()
                .HasForeignKey(o => o.DeliveryMethodId);

            builder.HasMany(o => o.OrderItems)
                .WithOne()
                .OnDelete(DeleteBehavior.Cascade); // Cascade delete for OrderItems when an Order is deleted
            builder.Property(o => o.Subtotal)
                .HasColumnType("decimal(18,2)");


        }
    }
}
