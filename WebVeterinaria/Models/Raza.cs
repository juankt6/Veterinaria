using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVeterinaria.Models;

public partial class Raza
{
    [Key]
    public int IdRaza { get; set; }

    public int IdEspecie { get; set; }

    public string Nombre { get; set; } = null!;

    public virtual Especie IdEspecieNavigation { get; set; } = null!;

    public virtual ICollection<Paciente> Pacientes { get; set; } = new List<Paciente>();
}
