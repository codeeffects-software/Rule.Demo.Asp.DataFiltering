using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CodeEffects.Demo.Asp.Filter.Entities;

[Table("Address")]
public partial class Address
{
    [Key]
    [Column("AddressID")]
    public int AddressId { get; set; }

    [Column("CountryID")]
    public int CountryId { get; set; }

    [StringLength(50)]
    public string Street { get; set; } = null!;

    [StringLength(50)]
    public string? Street2 { get; set; }

    [StringLength(50)]
    public string? City { get; set; }

    [StringLength(30)]
    public string? State { get; set; }

    [StringLength(30)]
    public string PostalCode { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [ForeignKey("CountryId")]
    [InverseProperty("Addresses")]
    public virtual Country Country { get; set; } = null!;

    [InverseProperty("BillingAddress")]
    public virtual ICollection<Customer> CustomerBillingAddresses { get; set; } = new List<Customer>();

    [InverseProperty("ShippingAddress")]
    public virtual ICollection<Customer> CustomerShippingAddresses { get; set; } = new List<Customer>();
}
