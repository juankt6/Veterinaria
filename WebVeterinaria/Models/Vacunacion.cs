using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace WebVeterinaria.Models;

public partial class Vacunacion
{
    [Key]

    public int IdVacunacion { get; set; }

    public int IdPaciente { get; set; }

    public int IdVacuna { get; set; }

    public int? IdAtencion { get; set; }

    public DateOnly FechaAplicacion { get; set; }

    public DateOnly? ProximaFecha { get; set; }

    public string? Lote { get; set; }

    public virtual Atencion? IdAtencionNavigation { get; set; }

    public virtual Paciente IdPacienteNavigation { get; set; } = null!;

    public virtual Vacuna IdVacunaNavigation { get; set; } = null!;
}
