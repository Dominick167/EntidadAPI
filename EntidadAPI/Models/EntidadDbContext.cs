using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EntidadAPI.Models;

public partial class EntidadDbContext : DbContext
{
    public EntidadDbContext()
    {
    }

    public EntidadDbContext(DbContextOptions<EntidadDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Persona> Personas { get; set; }

    public virtual DbSet<PersonaJuridica> PersonaJuridicas { get; set; }

    public virtual DbSet<PersonaNatural> PersonaNaturals { get; set; }

    public virtual DbSet<Telefono> Telefonos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Persona>(entity =>
        {
            entity.HasKey(e => e.IdPersona).HasName("PK__Persona__2EC8D2AC4AD6D525");
        });

        modelBuilder.Entity<PersonaJuridica>(entity =>
        {
            entity.HasKey(e => e.IdJuridica).HasName("PK__PersonaJ__D6225F64F4E33501");

            entity.HasOne(d => d.IdPersonaNavigation).WithMany(p => p.PersonaJuridicas)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PersonaJu__IdPer__3C69FB99");
        });

        modelBuilder.Entity<PersonaNatural>(entity =>
        {
            entity.HasKey(e => e.IdNatural).HasName("PK__PersonaN__32733640D31EE34C");

            entity.Property(e => e.Sexo).IsFixedLength();

            entity.HasOne(d => d.IdPersonaNavigation).WithMany(p => p.PersonaNaturals)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__PersonaNa__IdPer__398D8EEE");
        });

        modelBuilder.Entity<Telefono>(entity =>
        {
            entity.HasKey(e => e.IdTelefono).HasName("PK__Telefono__9B8AC75360589448");

            entity.HasOne(d => d.IdPersonaNavigation).WithMany(p => p.Telefonos)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Telefono__IdPers__3F466844");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
