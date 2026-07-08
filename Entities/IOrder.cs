using CodeEffects.Rule.Common.Attributes;

namespace CodeEffects.Demo.Asp.Filter.Entities;

public interface IOrder
{
	[ExcludeFromEvaluation]
	Customer Customer { get; set; }

	[Field(DisplayName = "Order ID", Description = "ID of the order", Min = 0, Max = 999999999, AllowCalculations = false, IncludeInCalculations = false)]
	int OrderId { get; set; }

	[Field(DisplayName = "Customer ID", Description = "ID of the customer", Min = 0, Max = 999999999, AllowCalculations = false, IncludeInCalculations = false)]
	int CustomerId { get; set; }

	[Field(DisplayName = "Sub Total", Description = "Sub total of the order", Min = -999999999, Max = 999999999)]
	decimal Sub { get; set; }

	[Field(DisplayName = "Tax", Description = "Total tax of the order", Min = -999999999, Max = 999999999)]
	decimal? Tax { get; set; }

	[Field(DisplayName = "Shipping Cost", Description = "Total shipping cost of the order", Min = -999999999, Max = 999999999)]
	decimal Freight { get; set; }

	[Field(DisplayName = "Date of Order", Description = "Date and time when the order was placed", DateTimeFormat = "MMM dd, yyyy hh:mm tt")]
	DateTime Placed { get; set; }

	[Field(DisplayName = "Date of Payment", Description = "Date and time when the order was paid", DateTimeFormat = "MMM dd, yyyy hh:mm tt")]
	DateTime? Paid { get; set; }

	[Field(DisplayName = "Date of Shipmint", Description = "Date and time when the order was shipped", DateTimeFormat = "MMM dd, yyyy hh:mm tt")]
	DateTime? Shipped { get; set; }

	[Field(CollectionSingleItemDisplayName = "Product")]
	ICollection<Product> Products { get; set; }
}