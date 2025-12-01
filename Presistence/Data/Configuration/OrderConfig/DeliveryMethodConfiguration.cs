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
    public class DeliveryMethodConfiguration : IEntityTypeConfiguration<DeliveryMethod>
    {
        public void Configure(EntityTypeBuilder<DeliveryMethod> builder)
        {
            builder.ToTable("DeliveryMethods");
            builder.Property(dm => dm.Price)
                   .HasColumnType("decimal(18,2)");
            builder.Property(o=>o.ShortName) 
                   .IsRequired()
                   .HasMaxLength(100);
            builder.Property(o=>o.Description)
                   .IsRequired()
                   .HasMaxLength(250);

        }
    }
}
