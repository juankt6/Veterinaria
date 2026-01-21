using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVeterinaria.Models;

public partial class FacturaDetalle
{
    [Key]
    public int IdFacturaDetalle { get; set; }

    public int IdFactura { get; set; }

    public int? IdAtencion { get; set; }

    public int? IdServicio { get; set; }

    public string Descripcion { get; set; } = null!;

    public decimal Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public decimal? TotalLinea { get; set; }

    public virtual Atencion? IdAtencionNavigation { get; set; }

    public virtual Factura IdFacturaNavigation { get; set; } = null!;

    public virtual Servicio? IdServicioNavigation { get; set; }
}
