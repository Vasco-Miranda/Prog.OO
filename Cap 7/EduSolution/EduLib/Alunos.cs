using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EduLib;

public partial class Alunos
{
    [Key]
    public int IDAluno { get; set; }

    [StringLength(50)]
    public string PrimeiroNome { get; set; } = null!;

    [StringLength(50)]
    public string Apelido { get; set; } = null!;

    public byte[]? Foto { get; set; }

    [InverseProperty("IDAlunoNavigation")]
    public virtual ICollection<Inscricoes> Inscricoes { get; set; } = new List<Inscricoes>();
}
