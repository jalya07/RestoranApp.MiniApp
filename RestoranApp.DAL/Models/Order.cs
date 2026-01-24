using System;
namespace RestoranApp.DAL.Models
{
	public class Order:BaseEntity
	{
		public decimal TotalAmount { get; set; }
		public DateTime Date { get; set; }

        
        public List<OrderItem> orderItems { get; set; }
        public Order()
        {
            orderItems = new List<OrderItem>();
        }

    }
}

