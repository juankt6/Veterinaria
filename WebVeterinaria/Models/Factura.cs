using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVeterinaria.Models;

public partial class Factura
{
    [Key]
    public int IdFactura { get; set; }

    public string Numero { get; set; } = null!;

    public DateTime FechaEmision { get; set; }

    public int IdCliente { get; set; }

    public decimal Subtotal { get; set; }

    public decimal Impuesto { get; set; }

    public decimal? Total { get; set; }

    public string MetodoPago { get; set; } = null!;

    public string EstadoPago { get; set; } = null!;

    public virtual ICollection<FacturaDetalle> FacturaDetalles { get; set; } = new List<FacturaDetalle>();

    public virtual Cliente IdClienteNavigation { get; set; } = null!;
}
