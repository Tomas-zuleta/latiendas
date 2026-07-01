using System;
using System.Collections.Generic;
using LaTiendaApi.ModelsTemp;
using Microsoft.EntityFrameworkCore;

namespace LaTiendaApi.Models;

public partial class Latienda1Context : DbContext
{
    public Latienda1Context()
    {
    }

    public Latienda1Context(DbContextOptions<Latienda1Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Categoria> Categorias { get; set; }
    public virtual DbSet<Producto> Productos { get; set; }
    public virtual DbSet<Role> Roles { get; set; }
    public virtual DbSet<Usuario> Usuarios { get; set; }
    public virtual DbSet<UsuarioRole> UsuarioRoles { get; set; }

   // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
      //  => optionsBuilder.UseSqlServer("Server= localhost\\SQLEXPRESS;Database=latienda1;Integrated Security=true;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Categoria>(entity =>
        {
            entity.HasKey(e => e.IdCategoria).HasName("PK_cat_id_categoria");

            entity.ToTable("categorias");

            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.Estado).HasColumnName("estado");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Producto>(entity =>
        {
            entity.HasKey(e => e.IdProducto).HasName("PK_pro_id_producto");

            entity.ToTable("productos");

            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.Estado).HasColumnName("estado");
            entity.Property(e => e.IdCategoria).HasColumnName("id_categoria");
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("nombre");
            entity.Property(e => e.Precio)
                .HasColumnType("decimal(13, 2)")
                .HasColumnName("precio");
            entity.Property(e => e.Stock).HasColumnName("stock");

            entity.HasOne(d => d.objCategoria).WithMany(p => p.Productos)
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_pro_id_categoria");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RolId);

            entity.ToTable("roles");

            entity.Property(e => e.RolId)
                .HasColumnName("rolId");

            entity.Property(e => e.Nombre)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.UsuarioId);

            entity.ToTable("usuarios");

            entity.Property(e => e.UsuarioId)
                .HasColumnName("usuarioId");

            entity.Property(e => e.TipoDoc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("tipo_doc");

            entity.Property(e => e.NroDoc)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("nro_doc");

            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("nombre");

            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .IsUnicode(false)
                .HasColumnName("email");

            entity.Property(e => e.PasswordHash)
                .HasColumnName("PasswordHash");

            entity.Property(e => e.PasswordSalt)
                .HasColumnName("PasswordSalt");
        });

        modelBuilder.Entity<UsuarioRole>(entity =>
        {
            entity.HasKey(e => e.UsuarioRolId);

            entity.ToTable("usuarioRoles");

            entity.Property(e => e.UsuarioRolId)
                .HasColumnName("usuarioRolId");

            entity.Property(e => e.UsuarioId)
                .HasColumnName("usuarioId");

            entity.Property(e => e.RolId)
                .HasColumnName("rolId");

            entity.HasOne(d => d.Usuario)
                .WithMany(p => p.UsuarioRoles)
                .HasForeignKey(d => d.UsuarioId)
                .HasConstraintName("FK_usuariorol_usuario");

            entity.HasOne(d => d.Rol)
                .WithMany(p => p.UsuarioRoles)
                .HasForeignKey(d => d.RolId)
                .HasConstraintName("FK_usuariorol_rol");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}