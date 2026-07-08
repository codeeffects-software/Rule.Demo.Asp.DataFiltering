using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CodeEffects.Demo.Asp.Filter.Entities;

[Table("Order")]
public partial class Order
{
	[Key]
	[Column("OrderID")]
	public int OrderId { get; set; } = 0;

	[Column("CustomerID")]
	public int CustomerId { get; set; } = 0;

	[Column(TypeName = "money")]
	public decimal Sub { get; set; } = 0m;

    [Column(TypeName = "money")]
    public decimal? Tax { get; set; }

	[Column(TypeName = "money")]
	public decimal Freight { get; set; } = 0m;

	[Column(TypeName = "datetime")]
	public DateTime Placed { get; set; } = DateTime.MinValue;

    [Column(TypeName = "datetime")]
    public DateTime? Paid { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? Shipped { get; set; }

    [ForeignKey("CustomerId")]
    [InverseProperty("Orders")]
    public virtual Customer Customer { get; set; } = null!;

    [ForeignKey("OrderId")]
    [InverseProperty("Orders")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
