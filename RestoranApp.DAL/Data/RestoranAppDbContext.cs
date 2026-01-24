using System;
using Microsoft.EntityFrameworkCore;
using RestoranApp.DAL.Models;

namespace RestoranApp.DAL.Data
{
	public class RestoranAppDbContext:DbContext
	{
		public DbSet<MenuItem> menuItems { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=localhost,1433;Database=RestoranApp;User Id=sa;Password=CodeWithArjun123;TrustServerCertificate=True;");
            base.OnConfiguring(optionsBuilder);
        }

    }
}

