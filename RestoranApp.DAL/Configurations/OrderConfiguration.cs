using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestoranApp.DAL.Models;

namespace RestoranApp.DAL
{
    public class OrderConfiguration : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.ToTable("Order");
            builder.HasKey(o => o.Id);
            builder.Property(o => o.TotalAmount)
                .IsRequired()
                .HasColumnType("decimal(18,2)"); 
            builder.Property(o => o.Date)
                .IsRequired();
            builder.HasData
                (
                new Order
                {
                    Id = 1,
                    TotalAmount = 36m,
                    Date = new DateTime(2025, 1, 10)
                },
                new Order
                {
                    Id = 2,
                    TotalAmount = 15m,
                    Date = new DateTime(2025, 1, 11)
                },
                new Order
                {
                    Id = 3,
                    TotalAmount = 54m,
                    Date = new DateTime(2025, 1, 12)
                },
                new Order
                {
                    Id = 4,
                    TotalAmount = 25m,
                    Date = new DateTime(2025, 1, 13)
                },
                new Order
                {
                    Id = 5,
                    TotalAmount = 20m,
                    Date = new DateTime(2025, 1, 14)
                },
                new Order
                {
                    Id = 6,
                    TotalAmount = 64m,
                    Date = new DateTime(2025, 1, 15)
                },
                new Order
                {
                    Id = 7,
                    TotalAmount = 9m,
                    Date = new DateTime(2025, 1, 16)
                }

                );
        }
    }
}

