using System;
using System.Collections.Generic;
using System.Text;

namespace RepoGenFormsApp
{
    public sealed class Encomenda : IEquatable<Encomenda>
    {
        /// <summary>
        /// Devolve o código associado à encomenda.
        /// </summary>
        public string Codigo { get; }

        /// <summary>
        /// Devolve ou define o nome do cliente associado à encomenda.
        /// </summary>
        public string Cliente { get; set; }

        /// <summary>
        /// Devolve ou define o valor associado à encomenda.
        /// </summary>
        public decimal Valor { get; set; }

        /// <summary>
        /// Devolve ou define o estado de entrega associado à encomenda.
        /// </summary>
        public bool Entregue { get; set; }

        /// <summary>
        /// Inicializa uma nova encomenda com o seu código, nome de cliente e valor.
        /// </summary>
        /// <param name="codigo"> Código da encomenda. </param>
        /// <param name="cliente"> Nome do cliente. </param>
        /// <param name="valor"> Valor da encomenda. </param>
        /// <exception cref="ArgumentException"> O código ou nome do cliente é nulo, vazio ou contem apenas espaços em branco.</exception>
        /// <exception cref="ArgumentOutOfRangeException"> O valor da encomenda é negativo. </exception>
        public Encomenda(string codigo, string cliente, decimal valor)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                throw new ArgumentException("O código da encomenda é obrigatório.", nameof(codigo));

            if (string.IsNullOrWhiteSpace(cliente))
                throw new ArgumentException("O nome do cliente é obrigatório.", nameof(cliente));

            if (valor < 0)
                throw new ArgumentOutOfRangeException(nameof(valor), "O valor não pode ser negativo.");

            Codigo = codigo.Trim().ToUpperInvariant();
            Cliente = cliente.Trim();
            Valor = valor;
        }

        /// <summary>
        /// Verifica se uma dada Encomenda tem o mesmo código que a atual.
        /// </summary>
        /// <param name="other"> Encomenda a comparar com a atual. </param>
        /// <returns><see langword="true"/> se other não for nulo e tiver o mesmo código; caso contrário, <see langword="false"/>.</returns>
        public bool Equals(Encomenda? other) => other is not null && Codigo == other.Codigo;

        /// <summary>
        /// Verifica se um dado objeto é igual à encomenda atual. 
        /// </summary>
        /// <param name="obj"> O objeto a comparar com a encomenda atual.</param>
        /// <returns><see langword="true"/> se o objeto dado é igual à encomenda atual; caso contrário, <see langword="false"/>.</returns>
        public override bool Equals(object? obj) => obj is Encomenda other && Equals(other);


        /// <summary>
        /// Devolve o hash code da encomenda atual baseado no seu código.
        /// </summary>
        /// <returns>A hash code for the current object.</returns>
        public override int GetHashCode() => Codigo.GetHashCode();

        /// <summary>
        /// Representa a encomenda como uma string.
        /// </summary>
        /// <returns> Uma string contendo o código, o cliente, o valor e o estado de entrega da encomenda.</returns>
        public override string ToString() =>
            $"[{Codigo}] {Cliente} — {Valor:C2} | {(Entregue ? "Entregue" : "Pendente")}";
    }
}
