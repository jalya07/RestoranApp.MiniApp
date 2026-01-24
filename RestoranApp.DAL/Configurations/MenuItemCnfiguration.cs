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
            builder.HasData
                (
                    new MenuItem
                    {
                        Id=1,
                        Name="Cezar Salad",
                        Price=12,
                        Category="Salad"
                    },
                    new MenuItem
                    {
                        Id = 2,
                        Name = "Greek Salad",
                        Price = 10,
                        Category = "Salad"
                    },
                new MenuItem
                    {
                        Id = 3,
                        Name = "Chicken Burger",
                        Price = 15,
                        Category = "Fast Food"
                    },
                new MenuItem
                    {
                        Id = 4,
                        Name = "Margherita Pizza",
                        Price = 18,
                        Category = "Pizza"
                    },
                new MenuItem
                    {
                        Id = 5,
                        Name = "Beef Steak",
                        Price = 25,
                        Category = "Main Dish"
                    },
                new MenuItem
                    {
                        Id = 6,
                        Name = "Spaghetti Carbonara",
                        Price = 16,
                        Category = "Pasta"
                    },
                new MenuItem
                    {
                        Id = 7,
                        Name = "Chocolate Cake",
                        Price = 9,
                        Category = "Dessert"
                    }
                );
        }
    }
}

