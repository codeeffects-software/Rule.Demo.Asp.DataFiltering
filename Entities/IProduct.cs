using CodeEffects.Rule.Common.Attributes;

namespace CodeEffects.Demo.Asp.Filter.Entities;

public interface IProduct
{
	[ExcludeFromEvaluation]
	Color Color { get; set; }

	[ExcludeFromEvaluation]
	Manufacturer Manufacturer { get; set; }

	[ExcludeFromEvaluation]
	ProductType ProductType { get; set; }

	[ExcludeFromEvaluation]
	Size Size { get; set; }

	[ExcludeFromEvaluation]
	ICollection<Order> Orders { get; set; }

	[Field(DisplayName = "Product ID", Description = "ID of the product", Min = 0, Max = 999999999, AllowCalculations = false, IncludeInCalculations = false)]
	int ProductId { get; set; }

	[Field(DisplayName = "Manufacturer", Description = "Product manufacturer", DataSourceName = "Manufacturers", IncludeInCalculations = false, AllowCalculations = false)]
	int ManufacturerId { get; set; }

	[Field(DisplayName = "Type", Description = "Product type", DataSourceName = "ProductTypes", IncludeInCalculations = false, AllowCalculations = false)]
	int ProductTypeId { get; set; }

	[Field(DisplayName = "Color", Description = "Product color", DataSourceName = "Colors", IncludeInCalculations = false, AllowCalculations = false)]
	int ColorId { get; set; }

	[Field(DisplayName = "Size", Description = "Product size", DataSourceName = "Sizes", IncludeInCalculations = false, AllowCalculations = false)]
	int SizeId { get; set; }

	[Field(DisplayName = "SKU Number", Description = "Product SKU number", Max = 50)]
	string Sku { get; set; }

	[Field(Description = "Product description", Max = 50)]
	string? Description { get; set; }

	[Field(Description = "Product weight", Min = 0, Max = 999999)]
	decimal? Weight { get; set; }

	[Field(Description = "Product cost", Min = -999999999, Max = 999999999)]
	decimal Cost { get; set; }

	[Field(DisplayName = "Date manufactured", Description = "Date when the product was manufactured", DateTimeFormat = "MMM dd, yyyy")]
	DateTime Manufactured { get; set; }
}