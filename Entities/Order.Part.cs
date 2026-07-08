using CodeEffects.Rule.Common.Attributes;

namespace CodeEffects.Demo.Asp.Filter.Entities;

public partial class Order : IOrder
{
	[Field(DisplayName = "Total", Description = "Total amount of the order", Min = -999999999, Max = 999999999)]
	public decimal Total { get { return this.Sub + (this.Tax ?? 0m) + this.Freight; } }
}