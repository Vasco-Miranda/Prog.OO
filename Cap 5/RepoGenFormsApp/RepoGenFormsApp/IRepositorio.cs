using System;
using System.Collections.Generic;
using System.Text;

namespace RepoGenFormsApp
{
    internal interface IRepositorio<T>
    {
        /// <summary>
        /// Devolve o número de entradas no repositório.
        /// </summary>
        /// <value> Número de entradas do repositório. </value>
        int Contar { get; }

        /// <summary>
        /// Adiciona uma entrada ao repositório
        /// </summary>
        /// <param name="item"> item a adicionar. Can't be null </param>
        void Adicionar(T item);

        /// <summary>
        /// Remove a entrada dada do repositório.
        /// </summary>
        /// <param name="item"> O item a remover. </param>
        /// <returns><see langword="true"/> se o item foi removido; se não, <see langword="false"/>.</returns>
        bool Remover(T item);

        /// <summary>
        /// Obtém o elemento existente no índice especificado.
        /// </summary>
        /// <param name="indice">O índice baseado em zero do elemento. <c> indice >= 0 && indice < Count </c></param>
        /// <returns> O elemento no índice especificado. </returns>
        T? ObterPorIndice(int indice);

        /// <summary>
        /// Devolve um enumerável de todas as entradas do repositório.
        /// </summary>
        /// <returns> Enumerável com as entradas do repositório. </returns>
        IEnumerable<T> ObterTodos();
    }
}
