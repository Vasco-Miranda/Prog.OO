using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace InscricoesFormsApp1
{
    internal class Disciplina: IEnumerable
    {
        private string nome;

        private ArrayList alunos;

        public string Nome
        {
            get { return nome; }
        }

        public ArrayList Alunos
        {
            get { return alunos; }
        }

        public Disciplina(string nome)
        {
            this.nome = nome;
            alunos = new ArrayList();
        }

        public IEnumerator GetEnumerator()
        {
            // return alunos.GetEnumerator();
            return new AlunosDisciplinaEnumerator(this);
        }

        public Aluno GetAluno(int i)
        {
            return (Aluno) alunos[i];
        }

    }
}
