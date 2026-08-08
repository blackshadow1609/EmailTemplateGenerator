using System.Collections.Generic;

namespace EmailTemplateGenerator.Models
{
	public class OrderConfirmationModel
	{
		public string CustomerName { get; set; }
		public string OrderId { get; set; }
		public string Total { get; set; }
		public List<OrderItem> Items { get; set; }
	}

	public class OrderItem
	{
		public string Name { get; set; }
		public string Price { get; set; }
	}
}