using System;
namespace RestoranApp.DAL.Models
{
	public class BaseEntity
	{
		public int Id { get; set; }

        public class AuditableEntity : BaseEntity
        {
            public DateTime CreatedAt { get; set; }
            public DateTime UptadeAt { get; set; }
        }
    }
}

