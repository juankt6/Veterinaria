using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using WebVeterinaria.Models;

namespace WebVeterinaria.Models;

public partial class ClinicaVeterinariaContext : IdentityDbContext<IdentityUser>
{
    

    public ClinicaVeterinariaContext(DbContextOptions<ClinicaVeterinariaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Atencion> Atencions { get; set; }

    public virtual DbSet<Citum> Cita { get; set; }

    public virtual DbSet<Ciudad> Ciudads { get; set; }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Diagnostico> Diagnosticos { get; set; }

    public virtual DbSet<EspecialidadVet> EspecialidadVets { get; set; }

    public virtual DbSet<Especie> Especies { get; set; }

    public virtual DbSet<Factura> Facturas { get; set; }

    public virtual DbSet<FacturaDetalle> FacturaDetalles { get; set; }

    public virtual DbSet<Medicamento> Medicamentos { get; set; }

    public virtual DbSet<MovInventario> MovInventarios { get; set; }

    public virtual DbSet<Paciente> Pacientes { get; set; }

    public virtual DbSet<Producto> Productos { get; set; }

    public virtual DbSet<Raza> Razas { get; set; }

    public virtual DbSet<RecetaDetalle> RecetaDetalles { get; set; }

    public virtual DbSet<Recetum> Receta { get; set; }

    public virtual DbSet<Servicio> Servicios { get; set; }

    public virtual DbSet<Tratamiento> Tratamientos { get; set; }

    public virtual DbSet<Vacuna> Vacunas { get; set; }

    public virtual DbSet<Vacunacion> Vacunacions { get; set; }

    public virtual DbSet<Veterinario> Veterinarios { get; set; }

public DbSet<WebVeterinaria.Models.VwStockActual> VwStockActual { get; set; } = default!;

   

   
}
