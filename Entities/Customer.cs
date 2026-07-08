using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CodeEffects.Demo.Asp.Filter.Entities;

[Table("Customer")]
public partial class Customer
{
	[Key]
	[Column("CustomerID")]
	public int CustomerId { get; set; } = 0;

    [Column("BillingAddressID")]
    public int BillingAddressId { get; set; }

    [Column("ShippingAddressID")]
    public int ShippingAddressId { get; set; }

    [StringLength(50)]
    public string FirstName { get; set; } = null!;

    [StringLength(50)]
    public string LastName { get; set; } = null!;

    [StringLength(50)]
    public string? CompanyName { get; set; }

    [StringLength(150)]
    [Unicode(false)]
    public string? Email { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? CellPhone { get; set; }

    [ForeignKey("BillingAddressId")]
    [InverseProperty("CustomerBillingAddresses")]
    public virtual Address BillingAddress { get; set; } = null!;

    [InverseProperty("Customer")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();

    [ForeignKey("ShippingAddressId")]
    [InverseProperty("CustomerShippingAddresses")]
    public virtual Address ShippingAddress { get; set; } = null!;
}
