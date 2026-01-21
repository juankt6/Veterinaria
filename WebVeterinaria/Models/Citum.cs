using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVeterinaria.Models;

public partial class Citum
{
    [Key]
    public int IdCita { get; set; }

    public int IdPaciente { get; set; }

    public int? IdVeterinario { get; set; }

    public DateTime FechaHora { get; set; }

    public string? Motivo { get; set; }

    public string Estado { get; set; } = null!;

    public DateTime CreadoEn { get; set; }

    public virtual ICollection<Atencion> Atencions { get; set; } = new List<Atencion>();

    public virtual Paciente IdPacienteNavigation { get; set; } = null!;

    public virtual Veterinario? IdVeterinarioNavigation { get; set; }
}
