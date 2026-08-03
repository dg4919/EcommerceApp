using Ecommerce.Data.Entity.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecommerce.Data.Configuration.Config
{
    class ProductConfiguration : EntityMappingConfiguration<Product>
    {
        public override void Map(EntityTypeBuilder<Product> builder)
        {
            // setting up primary & foreign key
            builder
               .HasKey(x => x.Id);

            // properties
            builder
               .Property(x => x.Id)
               .HasColumnName("ProductId")
               .ValueGeneratedOnAdd()
               .UseIdentityColumn(seed: 1001, increment: 1);

            builder
               .Property(x => x.Name)
               .HasColumnType("varchar(100)")
               .IsRequired();

            builder
              .Property(x => x.Description)
              .HasColumnType("varchar(500)")
              .IsRequired();

            builder
               .Property(x => x.Price)
               .HasColumnType("decimal(18,2)")
               .IsRequired();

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
               .ToTable("TblProduct", t => t.HasCheckConstraint("CK_Product_Price", "[Price] >= 100"));
        }
    }

}
