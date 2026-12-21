using System;
using System.Collections.Generic;
using System.Text;

namespace RepoGenFormsApp
{
    public sealed class GestorEncomendas
    {
        /// <summary>
        /// Guarda um repositório de encomendas
        /// </summary>
        private readonly IRepositorio<Encomenda> _repositorio = new RepositorioMemoria<Encomenda>();

        /// <summary>
        /// Guarda encomendas indexadas pelo seu código.
        /// </summary>
        /// <remarks> Códigos de encomenda são comparados ignorando capitalização.</remarks>
        private readonly Dictionary<string, Encomenda> _porCodigo = new(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Guarda encomendas à espera de serem expedidas.
        /// </summary>
        /// <remarks> Encomendas são expedidas por ordem de chegada (FIFO). </remarks>
        private readonly Queue<Encomenda> _filaExpedicao = new();


        /// <summary>
        /// Devolve o número total de encomendas.
        /// </summary>
        public int TotalEncomendas => _repositorio.Contar;

        /// <summary>
        /// Devolve o número de encomendas na fila para serem expedidas.
        /// </summary>
        public int TotalNaFila => _filaExpedicao.Count;

        /// <summary>
        /// Regista uma encomenda no repositório e na fila de expedição.
        /// </summary>
        /// <param name="encomenda"> Encomenda a ser registada. </param>
        /// <returns><see langword="true"/> se a encomenda for registada; <see langword="false"/> se já existir uma encomenda com
        /// o mesmo código.</returns>
        public bool RegistarEncomenda(Encomenda encomenda)
        {
            if (_porCodigo.ContainsKey(encomenda.Codigo))
                return false;

            _repositorio.Adicionar(encomenda);
            _porCodigo.Add(encomenda.Codigo, encomenda);
            _filaExpedicao.Enqueue(encomenda);
            return true;
        }

        /// <summary>
        /// Pesquisa uma encomenda pelo código.
        /// </summary>
        /// <remarks>O código é submetido a remoção dos espaços iniciais e finais antes da
        /// pesquisa.</remarks>
        /// <param name="codigo">Código da encomenda a pesquisar.</param>
        /// <returns>Encomenda correspondente ao código ou <see langword="null"/> quando não é encontrada.</returns>
        public Encomenda? PesquisarPorCodigo(string codigo) =>
            _porCodigo.TryGetValue(codigo.Trim(), out Encomenda? encomenda) ? encomenda : null;

        /// <summary>
        /// Obtém a próxima encomenda a ser expedida sem a remover da fila.
        /// </summary>
        /// <returns>A próxima encomenda da fila de expedição, ou <see langword="null"/> se a fila estiver vazia.</returns>
        public Encomenda? VerProximaExpedicao() =>
            _filaExpedicao.Count > 0 ? _filaExpedicao.Peek() : null;

        /// <summary>
        /// Expede a próxima encomenda da fila.
        /// </summary>
        /// <returns>A encomenda expedida, ou <c>null</c> quando a fila está vazia.</returns>
        public Encomenda? ExpedirProximaEncomenda()
        {
            if (_filaExpedicao.Count == 0)
                return null;

            Encomenda encomenda = _filaExpedicao.Dequeue();
            encomenda.Entregue = true;
            return encomenda;
        }

        /// <summary>
        /// Lists all orders.
        /// </summary>
        /// <returns>An enumerable collection of all orders.</returns>
        public IEnumerable<Encomenda> ListarEncomendas() => _repositorio.ObterTodos();
    }
}
