using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace BibliotecaFormsApp1
{
    internal class Biblioteca : IEnumerable
    {
        private Livro[] livros = new Livro[10];

        public Biblioteca() 
        {
            string autor1 = "Mia Couto";
            string autor2 = "Alice Vieira";
            string autor3 = "Fernando Pessoa";
            string autor4 = "José Saramago";

            livros[0] = new Livro("A Confirssão da Leoa", autor1, 2012);
            livros[1] = new Livro("Leandro, Rei da Helíria", autor2, 1991);
            livros[2] = new Livro("A Mensagem", autor3, 1934);
            livros[3] = new Livro("Memorial do Convento", autor4, 1972);
            livros[4] = new Livro("Jesusalem", autor1, 2009);
            livros[5] = new Livro("Caim", autor4, 2009);
        }

        public IEnumerator GetEnumerator()
        {
            return new BibliotecaEnumerator(livros);
            // return livros.GetEnumerator();
        }

        public IEnumerable GetLivros(bool inverso)
        {
            if (inverso)
            {
                for (int i = livros.Length - 1; i >= 0; i--)
                {
                    yield return livros[i];
                }
            } else
            {
                foreach (Livro l in livros)
                {
                    yield return l;
                }
            }
        }

        public IEnumerable LivrosDoAutor(string autor)
        {
            foreach (Livro l in livros)
            {
                if (l.Autor == autor)
                {
                    yield return l;
                }
            }
        }
        
        public IEnumerable LivrosAte(int n)
        {
            for (int i = 0; i < n; i++)
            {
                yield return livros[i];
            }
        }

        public IEnumerable LivrosAteAno(int ano)
        {
            foreach (Livro l in livros)
            {
                if (l.Ano <= ano)
                {
                    yield return l;
                }

            }
        }
    }
}
