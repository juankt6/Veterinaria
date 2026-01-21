using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVeterinaria.Models;

public partial class MovInventario
{
    [Key]
    public int IdMovimiento { get; set; }

    public DateTime FechaHora { get; set; }

    public string Tipo { get; set; } = null!;

    public int IdProducto { get; set; }

    public decimal Cantidad { get; set; }

    public string? Referencia { get; set; }

    public int? IdAtencion { get; set; }

    public virtual Atencion? IdAtencionNavigation { get; set; }

    public virtual Producto IdProductoNavigation { get; set; } = null!;
}
