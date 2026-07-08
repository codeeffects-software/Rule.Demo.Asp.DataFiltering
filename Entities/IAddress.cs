using CodeEffects.Rule.Common.Attributes;

namespace CodeEffects.Demo.Asp.Filter.Entities
{
	public interface IAddress
	{
		[ExcludeFromEvaluation]
		int AddressId { get; set; }

		[ExcludeFromEvaluation]
		Country Country { get; set; }

		[ExcludeFromEvaluation]
		ICollection<Customer> CustomerBillingAddresses { get; set; }

		[ExcludeFromEvaluation]
		ICollection<Customer> CustomerShippingAddresses { get; set; }

		[Parent("BillingAddress", "Billing Country", "Customer's billing country")]
		[Parent("ShippingAddress", "Shipping Country", "Customer's shipping country")]
		[Field(DataSourceName = "Countries", IncludeInCalculations = false, AllowCalculations = false)]
		int CountryId { get; set; }

		[Parent("BillingAddress", "Billing Street", "Customer's billing street")]
		[Parent("ShippingAddress", "Shipping Street", "Customer's shipping street")]
		[Field(Max = 50, Filter = "streets")]
		string Street { get; set; }

		[Parent("BillingAddress", "Billing Apt", "Customer's billing apartment number or PO box")]
		[Parent("ShippingAddress", "Shipping Apt", "Customer's shipping apartment number or PO box")]
		[Field(Max = 50, Filter = "streets")]
		string? Street2 { get; set; }

		[Parent("BillingAddress", "Billing City", "Customer's billing city")]
		[Parent("ShippingAddress", "Shipping City", "Customer's shipping city")]
		[Field(Max = 50, Filter = "cities")]
		string? City { get; set; }

		[Parent("BillingAddress", "Billing State", "Customer's billing state or region")]
		[Parent("ShippingAddress", "Shipping State", "Customer's shipping state or region")]
		[Field(Max = 30, Filter = "states")]
		string? State { get; set; }

		[Parent("BillingAddress", "Billing Zip", "Customer's billing ZIP or postal code")]
		[Parent("ShippingAddress", "Shipping Zip", "Customer's shipping ZIP or postal code")]
		[Field(Max = 30, Filter = "zips")]
		string PostalCode { get; set; }

		[Parent("BillingAddress", "Billing Phone", "Customer's billing phone number")]
		[Parent("ShippingAddress", "Shipping Phone", "Customer's shipping phone number")]
		[Field(Max = 20, Filter = "phones")]
		string? Phone { get; set; }
	}
}