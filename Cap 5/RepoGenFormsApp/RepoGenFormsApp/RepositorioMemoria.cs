using System;
using System.Collections.Generic;
using System.Text;

namespace RepoGenFormsApp
{
    public sealed class RepositorioMemoria<T> : IRepositorio<T>
    {
        private readonly List<T> _itens = [];

        public int Contar => _itens.Count;

        public void Adicionar(T item)
        {
            ArgumentNullException.ThrowIfNull(item);
            _itens.Add(item);
        }

        public bool Remover(T item)
        {
            if (item is null)
                return false;

            return _itens.Remove(item);
        }

        public T? ObterPorIndice(int indice)
        {
            if (indice < 0 || indice >= _itens.Count)
                throw new ArgumentOutOfRangeException("Índice fora dos limites da lista.");

            return _itens[indice];
        }

        public IEnumerable<T> ObterTodos()
        {
            foreach (T item in _itens)
                yield return item;
        }
    }
}
