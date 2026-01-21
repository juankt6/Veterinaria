using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVeterinaria.Models;

public partial class Producto
{
    [Key]
    public int IdProducto { get; set; }

    public string Codigo { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string Unidad { get; set; } = null!;

    public decimal StockMinimo { get; set; }

    public bool Activo { get; set; }

    public virtual ICollection<MovInventario> MovInventarios { get; set; } = new List<MovInventario>();
}
