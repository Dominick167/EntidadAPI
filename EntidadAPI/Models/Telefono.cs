using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EntidadAPI.Models;

[Table("Telefono")]
public partial class Telefono
{
    [Key]
    public int IdTelefono { get; set; }

    public int IdPersona { get; set; }

    [StringLength(20)]
    public string Numero { get; set; } = null!;

    [StringLength(20)]
    public string? Tipo { get; set; }

    [ForeignKey("IdPersona")]
    [InverseProperty("Telefonos")]
    public virtual Persona IdPersonaNavigation { get; set; } = null!;
}
