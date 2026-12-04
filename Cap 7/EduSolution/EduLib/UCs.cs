using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace EduLib;

public partial class UCs
{
    [Key]
    public int IDUC { get; set; }

    [StringLength(6)]
    public string Abreviatura { get; set; } = null!;

    [StringLength(150)]
    public string Nome { get; set; } = null!;

    public int Creditos { get; set; }

    [InverseProperty("IDUCNavigation")]
    public virtual ICollection<Inscricoes> Inscricoes { get; set; } = new List<Inscricoes>();
}
