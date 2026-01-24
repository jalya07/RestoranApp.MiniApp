using System;
namespace RestoranApp.DAL.Models
{
	public class MenuItem:BaseEntity
	{
		public string Name { get; set; } = null!;
		public int Price { get; set; }
		public string Category { get; set; } = null!;

        public List<OrderItem>  orderItems{ get; set; }
        public MenuItem()
        {
            orderItems = new List<OrderItem>();
        }
    }
}

