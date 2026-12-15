using System;
using System.Collections.Generic;
using System.Text;

namespace PautaFormsApp
{
    internal class Pauta
    {
        private string[] nomes = new string[30];
        private double[] notas = new double[30];

        private int count = 0;

        public int Count
        {
            get { return count; }
        }
        
        
        public void Adicionar(string aluno, double nota)
        {
            if (count == 30)
            {
                return;
            }

            nomes[count] = aluno;
            notas[count] = nota;
            count++;
        }

        public double this[int i]
        {
            get
            {
                if(i >= count || i < 0)
                {
                    throw new IndexOutOfRangeException();
                }

                return notas[i];
            }

            set
            {
                if (i >= count || i < 0)
                {
                    throw new IndexOutOfRangeException();
                }

                notas[i] = value;
            }
        }

        public double this[string nome] 
        {
            get
            {
                int i = Array.IndexOf(nomes, nome);

                if (i == -1)
                {
                    return -1;
                }

                return notas[i];
            }
        }

    }
}
