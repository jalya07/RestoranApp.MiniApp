using System;
using Microsoft.EntityFrameworkCore;
using RestoranApp.DAL.Models;

namespace RestoranApp.DAL.Data
{
	public class RestoranAppDbContext:DbContext
	{
		public DbSet<MenuItem> menuItems { get; set; }
        public DbSet<OrderItem> orderItems { get; set; }
        public DbSet<Order> orders { get; set; }

        public RestoranAppDbContext(DbContextOptions<RestoranAppDbContext> options)
       : base(options)
        {
       
        }

        // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        // {
        //     optionsBuilder.UseSqlServer("Server=localhost,1433;Database=RestoranApp;User Id=sa;Password=CodeWithArjun123;TrustServerCertificate=True;");
        //     base.OnConfiguring(optionsBuilder);
        // }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(RestoranAppDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

    }
}

