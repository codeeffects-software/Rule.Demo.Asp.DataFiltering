using CodeEffects.Rule.Common.Attributes;

namespace CodeEffects.Demo.Asp.Filter.Entities;

public interface ICustomer
{
	[ExcludeFromEvaluation]
	int BillingAddressId { get; set; }

	[ExcludeFromEvaluation]
	int ShippingAddressId { get; set; }

	[Field(DisplayName = "Customer ID", Description = "Customer's identification number", Min = 0, Max = 999999999, AllowCalculations = false, IncludeInCalculations = false)]
	int CustomerId { get; set; }

	[Field(DisplayName = "First Name", Description = "Customer's first name", Max = 50, Filter = "names")]
	string FirstName { get; set; }

	[Field(DisplayName = "Last Name", Description = "Customer's last name", Max = 50, Filter = "names")]
	string LastName { get; set; }

	[Field(DisplayName = "Company Name", Description = "Customer's company name", Max = 50, Filter = "names")]
	string? CompanyName { get; set; }

	[Field(DisplayName = "Cell Phone", Description = "Customer's cell phone number", Max = 20, Filter = "phones")]
	string? CellPhone { get; set; }

	[Field(DisplayName = "Email", Description = "Customer's email address", Max = 150, Filter = "emails")]
	string? Email { get; set; }

	[Field(CollectionSingleItemDisplayName = "Order")]
	ICollection<Order> Orders { get; set; }
}