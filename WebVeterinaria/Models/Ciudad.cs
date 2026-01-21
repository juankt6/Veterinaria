using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVeterinaria.Models;

public partial class Ciudad
{
    [Key]
    public int IdCiudad { get; set; }

    public string Nombre { get; set; } = null!;

    public string Provincia { get; set; } = null!;

    public virtual ICollection<Cliente> Clientes { get; set; } = new List<Cliente>();
}
