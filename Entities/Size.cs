using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace CodeEffects.Demo.Asp.Filter.Entities;

[Table("Size")]
public partial class Size
{
    [Key]
    [Column("SizeID")]
    public int SizeId { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string Name { get; set; } = null!;

    [InverseProperty("Size")]
    public virtual ICollection<Product> Products { get; set; } = new List<Product>();
}
