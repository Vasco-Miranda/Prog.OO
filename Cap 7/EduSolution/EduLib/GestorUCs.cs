using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace EduLib
{
    public class GestorUCs
    {
        private readonly DbContextOptions<EduContext> _opcoes;

        public GestorUCs(string connectionString)
        {
            _opcoes = new DbContextOptionsBuilder<EduContext>()
                .UseSqlServer(connectionString)
                .Options;
        }

        private EduContext NovoContexto() => new EduContext(_opcoes);

        public List<UCs> Listar()
        {
            using EduContext db = NovoContexto();

            return db.UCs
                .AsNoTracking()
                .OrderBy(uc => uc.Nome)
                .ToList();
        }

        public void Inserir(UCs uc)
        {
            Validar(uc);
            using EduContext db = NovoContexto();

            if (db.UCs.Any(u => u.IDUC == uc.IDUC))
                throw new RegraNegocioException($"Já existe uma UC com o ID {uc.IDUC}");

            db.UCs.Add(uc);
            db.SaveChanges();
        }

        public void Alterar(UCs dados)
        {
            Validar(dados);
            using EduContext db = NovoContexto();

            UCs uc = db.UCs.Find(dados.IDUC)
                ?? throw new RegraNegocioException($"Não existe nenhuma UC com o ID {dados.IDUC}.");

            db.Entry(uc).CurrentValues.SetValues(dados);
            db.SaveChanges();
        }

        public void Apagar(int id)
        {
            using EduContext db = NovoContexto();

            UCs uc = db.UCs.Find(id) ??
                throw new RegraNegocioException($"Não existe nenhuma UC com o ID {id}.");

            int inscricoes = db.Inscricoes.Count(i => i.IDUC == id);
            if (inscricoes > 0)
            {
                throw new RegraNegocioException(
                    $"A UC {uc.Abreviatura} não pode ser apagada: tem {inscricoes} inscrição(ões).");
            }

            db.UCs.Remove(uc);
            db.SaveChanges();
        }

        private static void Validar(UCs uc)
        {
            if (uc.IDUC <= 0)
                throw new RegraNegocioException($"O ID da UC tem de ser um número positivo.");

            if (string.IsNullOrEmpty(uc.Abreviatura) || string.IsNullOrEmpty(uc.Nome))
                throw new RegraNegocioException($"A abreviatura e o nome são obrigatórios.");

            if (uc.Abreviatura.Length > 6 || uc.Nome.Length > 150)
                throw new RegraNegocioException($"A abreviatura tem no máximo 6 caracteres e o nome 150.");

            if (uc.Creditos < 1 || uc.Creditos > 60)
                throw new RegraNegocioException($"Os créditos têm de estar entre 1 e 60.");
        }
    }
}

    
