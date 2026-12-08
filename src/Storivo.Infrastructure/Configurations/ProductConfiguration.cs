using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Storivo.Core.Entities;

namespace Storivo.Infrastructure.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("products");

            builder.HasKey(p => p.Id);

            builder.Property(p => p.SKU)
                .IsRequired()
                .HasMaxLength(50);
            
            builder.HasIndex(p => p.SKU)
                .IsUnique();

            builder.Property(p => p.Name)
                .IsRequired()
                .HasMaxLength(150);
            
            builder.Property(p => p.Description)
                .HasMaxLength(1000);
            
            builder.Property(p => p.UnitPrice)
                .HasPrecision(18,2);
            
            builder.Property(p => p.QualityInStock)
                .IsRequired();
            
            builder.Property(p => p.CreatedAtUtc)
                .IsRequired();
        }
    }
}