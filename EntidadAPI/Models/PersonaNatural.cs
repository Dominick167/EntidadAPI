using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace EntidadAPI.Models;

[Table("PersonaNatural")]
public partial class PersonaNatural
{
    [Key]
    public int IdNatural { get; set; }

    public int IdPersona { get; set; }

    [StringLength(100)]
    public string Nombres { get; set; } = null!;

    [StringLength(100)]
    public string ApellidoPaterno { get; set; } = null!;

    [StringLength(100)]
    public string ApellidoMaterno { get; set; } = null!;

    public int Edad { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string Sexo { get; set; } = null!;

    [StringLength(50)]
    public string TipoDocumento { get; set; } = null!;

    [StringLength(20)]
    public string NumeroDocumento { get; set; } = null!;

    [StringLength(100)]
    public string? Email { get; set; }

    [ForeignKey("IdPersona")]
    [InverseProperty("PersonaNaturals")]

    [JsonIgnore]
    public virtual Persona IdPersonaNavigation { get; set; } = null!;
}
