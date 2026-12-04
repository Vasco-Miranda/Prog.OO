using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace EduLib;

public partial class EduContext : DbContext
{
    public EduContext(DbContextOptions<EduContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alunos> Alunos { get; set; }

    public virtual DbSet<Inscricoes> Inscricoes { get; set; }

    public virtual DbSet<UCs> UCs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alunos>(entity =>
        {
            entity.HasKey(e => e.IDAluno).HasName("PK_Alunos_IDAluno");

            entity.Property(e => e.IDAluno).ValueGeneratedNever();
        });

        modelBuilder.Entity<Inscricoes>(entity =>
        {
            entity.HasKey(e => new { e.IDAnoLetivo, e.IDAluno, e.IDUC }).HasName("PK_Inscricoes_IDAnoLetivo_IDAluno_IDUC");

            entity.HasOne(d => d.IDAlunoNavigation).WithMany(p => p.Inscricoes).OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.IDUCNavigation).WithMany(p => p.Inscricoes).OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<UCs>(entity =>
        {
            entity.HasKey(e => e.IDUC).HasName("PK_UCs_IDUC");

            entity.Property(e => e.IDUC).ValueGeneratedNever();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
