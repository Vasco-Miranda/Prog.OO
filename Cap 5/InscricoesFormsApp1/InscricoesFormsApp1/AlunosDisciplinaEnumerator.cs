using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace InscricoesFormsApp1
{
    internal class AlunosDisciplinaEnumerator: IEnumerator
    {
        private Disciplina disciplina;
        private int item = -1;

        public AlunosDisciplinaEnumerator( Disciplina disciplina )
        {
            this.disciplina = disciplina;
            Reset();
        }

        public void Reset()
        {
            item = -1;
        }

        public bool MoveNext()
        {
            if (item == this.disciplina.Alunos.Count - 1)
                return false;
            item++;
            return true;
        }

        public Object Current
        {
            get
            {
                if (item < 0 || item >= this.disciplina.Alunos.Count)
                    throw new InvalidOperationException("Enumerador incorretamente posicionado");
                return this.disciplina.GetAluno(item);
            }
        }
    }
}
