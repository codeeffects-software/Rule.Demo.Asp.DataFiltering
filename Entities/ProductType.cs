using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CodeEffects.Demo.Asp.Filter.Entities;

[Table("ProductType")]
public partial class ProductType
{
    [Key]
    [Column("ProductTypeID")]
    public int ProductTypeId { get; set; }

    [StringLength(20)]
    public string Name { get; set; } = null!;

    [InverseProperty("ProductType")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
