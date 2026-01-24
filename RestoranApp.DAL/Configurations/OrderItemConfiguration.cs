using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RestoranApp.DAL.Models;

namespace RestoranApp.DAL.Configurations
{
    public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
    {
        public void Configure(EntityTypeBuilder<OrderItem> builder)
        {
            builder.ToTable("OrderItem");
            builder.HasKey(oi => oi.Id);
            builder.Property(oi => oi.Count)
                .IsRequired();
            builder.HasOne(oi => oi.MenuItem)
                .WithMany(m => m.orderItems)
                .HasForeignKey(oi => oi.MenuItemId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasOne(oi => oi.Order)
            .WithMany(o => o.orderItems)
            .HasForeignKey(oi => oi.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
            builder.HasData
                (
                    new OrderItem
                    {
                        Id = 1,
                        Count = 2,
                        MenuItemId = 1,
                        OrderId = 6
                    },
                    new OrderItem
                    {
                        Id = 2,
                        Count = 1,
                        MenuItemId = 3,
                        OrderId = 4
                    },
                    new OrderItem
                    {   
                        Id = 3,
                        Count = 3,
                        MenuItemId = 4,
                        OrderId = 1
                    },
                    new OrderItem
                    {
                        Id = 4,
                        Count = 1,
                        MenuItemId = 5,
                        OrderId = 3
                    },
                    new OrderItem
                    {
                        Id = 5,
                        Count = 2,
                        MenuItemId = 2,
                        OrderId = 5
                    },
                    new OrderItem
                    {
                        Id = 6,
                        Count = 4,
                        MenuItemId = 6,
                        OrderId = 7
                    },
                    new OrderItem
                    {
                        Id = 7,
                        Count = 1,
                        MenuItemId = 7,
                        OrderId = 2
                    }
                );
        }
    }
}

