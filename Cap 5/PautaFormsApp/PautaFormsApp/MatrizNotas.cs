using System;
using System.Collections.Generic;
using System.Text;

namespace PautaFormsApp
{
    internal class MatrizNotas
    {
        private string[] nomes = new string[4];
        private string[] disciplinas = new string[3];
        private double[,] notas = new double[4,3];

        public double this[(string, string) par]
        {
            get
            {
                int nomeIndex = Array.IndexOf(nomes, par.Item1);
                int disciplinaIndex = Array.IndexOf(disciplinas, par.Item2);

                if (nomeIndex == -1 || disciplinaIndex == -1)
                {
                    return -1;
                }

                return notas[nomeIndex,disciplinaIndex];
            }
        }
    }
}
