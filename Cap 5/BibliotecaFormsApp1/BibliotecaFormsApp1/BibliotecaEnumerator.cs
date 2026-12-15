using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaFormsApp1
{
    internal class BibliotecaEnumerator : IEnumerator
    {
        Livro[] livros;
        int i = -1;

        public BibliotecaEnumerator( Livro[] livros )
        {
            this.livros = livros;
            Reset();
        }

        public object Current => livros[i];

        public bool MoveNext()
        {
            if (i+1 >= livros.Length || livros[i+1] == null) 
            {
                return false;
            }

            i++;
            return true;
        }

        public void Reset()
        {
            i = -1;
        }
    }
}
