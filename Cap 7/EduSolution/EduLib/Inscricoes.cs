using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EduLib;

[PrimaryKey("IDAnoLetivo", "IDAluno", "IDUC")]
public partial class Inscricoes
{
    [Key]
    public int IDAnoLetivo { get; set; }

    [Key]
    public int IDAluno { get; set; }

    [Key]
    public int IDUC { get; set; }

    public int? NotaFinal { get; set; }

    [ForeignKey("IDAluno")]
    [InverseProperty("Inscricoes")]
    public virtual Alunos IDAlunoNavigation { get; set; } = null!;

    [ForeignKey("IDUC")]
    [InverseProperty("Inscricoes")]
    public virtual UCs IDUCNavigation { get; set; } = null!;
}
