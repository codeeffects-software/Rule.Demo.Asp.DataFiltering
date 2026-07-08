using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CodeEffects.Demo.Asp.Filter.Entities;

[Table("Product")]
public partial class Product
{
	[Key]
	[Column("ProductID")]
	public int ProductId { get; set; } = 0;

	[Column("ManufacturerID")]
	public int ManufacturerId { get; set; }

    [Column("ProductTypeID")]
    public int ProductTypeId { get; set; }

    [Column("ColorID")]
    public int ColorId { get; set; }

    [Column("SizeID")]
    public int SizeId { get; set; }

    [Column("SKU")]
    [StringLength(50)]
    [Unicode(false)]
    public string Sku { get; set; } = null!;

    [StringLength(100)]
    public string? Description { get; set; }

    [Column(TypeName = "decimal(8, 2)")]
    public decimal? Weight { get; set; }

	[Column(TypeName = "money")]
	public decimal Cost { get; set; } = 0m;

	public DateTime Manufactured { get; set; }

    [ForeignKey("ColorId")]
    [InverseProperty("Products")]
    public virtual Color Color { get; set; } = null!;

    [ForeignKey("ManufacturerId")]
    [InverseProperty("Products")]
    public virtual Manufacturer Manufacturer { get; set; } = null!;

    [ForeignKey("ProductTypeId")]
    [InverseProperty("Products")]
    public virtual ProductType ProductType { get; set; } = null!;

    [ForeignKey("SizeId")]
    [InverseProperty("Products")]
    public virtual Size Size { get; set; } = null!;

    [ForeignKey("ProductId")]
    [InverseProperty("Products")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
