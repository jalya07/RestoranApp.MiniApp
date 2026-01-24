using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestoranApp.DAL.Models;

namespace RestoranApp.DAL.Configurations
{
    public class MenuItemCnfiguration : IEntityTypeConfiguration<MenuItem>
    {
        public void Configure(EntityTypeBuilder<MenuItem> builder)
        {
            builder.ToTable("Menu");
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Name)
                .IsRequired()
                .HasMaxLength(500);
            builder.Property(m => m.Price)
                .IsRequired();
            builder.Property(m => m.Category)
                .IsRequired()
                .HasMaxLength(500);

        }
    }
}

