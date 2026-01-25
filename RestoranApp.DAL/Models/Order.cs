using System;
namespace RestoranApp.DAL.Models
{
	public class Order:BaseEntity
	{
		public decimal TotalAmount { get; set; }
		public DateTime Date { get; set; }

        
        public List<OrderItem> OrderItems { get; set; }
        public Order()
        {
            OrderItems = new List<OrderItem>();
        }

    }
}

