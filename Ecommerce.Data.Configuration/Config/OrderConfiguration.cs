using Ecommerce.Data.Entity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Data.Configuration.Config
{
    class OrderConfiguration : EntityMappingConfiguration<Order>
    {
        public override void Map(EntityTypeBuilder<Order> builder)
        {
            // setting up primary & foreign key
            builder
               .HasKey(x => x.Id);

            // properties
            builder
               .Property(x => x.Id)
               .HasColumnName("OrderId")
               .ValueGeneratedOnAdd()
               .UseIdentityColumn(seed: 1001, increment: 1);

            // audit properties
            builder
               .Property(x => x.CreatedBy)
               .IsRequired();

            builder
               .Property(x => x.UpdatedBy)
               .IsRequired(false);

            builder
               .Property(x => x.CreatedDate)
               .IsRequired();

            builder
               .Property(x => x.UpdatedDate)
               .IsRequired(false);

            // check constraints
            builder
               .ToTable("TblOrder");
        }
    }

}
