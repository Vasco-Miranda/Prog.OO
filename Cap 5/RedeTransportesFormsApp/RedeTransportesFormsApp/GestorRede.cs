using RedeTransportesFormsApp.Interfaces;
using RedeTransportesFormsApp.Objects;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace RedeTransportesFormsApp
{
    public sealed class GestorRede : IEnumerable
    {
        private readonly Hashtable _equipamentos = new();
        private readonly Queue _filaInspecao = new();
        private readonly ArrayList _relatorios = new();

        public int TotalEquipamentos => _equipamentos.Count;
        public int TotalNaFila => _filaInspecao.Count;
        public int TotalRelatorios => _relatorios.Count;

        public Equipamento? this[CodigoEquipamento codigo]
        {
            get => _equipamentos[codigo] as Equipamento;
            set
            {
                if (value is not null)
                    _equipamentos[codigo] = value;
            }
        }

        public Equipamento? this[string codigoTexto]
        {
            get => this[new CodigoEquipamento(codigoTexto)];
            set => this[new CodigoEquipamento(codigoTexto)] = value;
        }

        public bool RegistarEquipamento(Equipamento equipamento)
        {
            if (_equipamentos.ContainsKey(equipamento.Codigo))
                return false;

            _equipamentos.Add(equipamento.Codigo, equipamento);
            return true;
        }

        public void EnfileirarInspecao(CodigoEquipamento codigo)
        {
            if (!_equipamentos.ContainsKey(codigo))
                throw new KeyNotFoundException($"Equipamento '{codigo}' não existe na rede.");

            _filaInspecao.Enqueue(codigo);
        }

        public CodigoEquipamento? ChamarProximaInspecao()
        {
            if (_filaInspecao.Count == 0)
                return null;

            CodigoEquipamento proximo = (CodigoEquipamento)_filaInspecao.Dequeue()!;
            return proximo;
        }

        public string? VerProximaInspecao() =>
            _filaInspecao.Count > 0 ? _filaInspecao.Peek()!.ToString() : null;

        public int GerarRelatorios()
        {
            int adicionados = 0;
            foreach (DictionaryEntry entrada in _equipamentos)
            {
                if (entrada.Value is IRelatorioEstado relatorio)
                {
                    _relatorios.Add(relatorio.GerarLinhaResumo());
                    adicionados++;
                }
            }
            return adicionados;
        }

        public IEnumerable ListarRelatorios()
        {
            foreach (object linha in _relatorios)
                yield return linha;
        }

        public IEnumerable EquipamentosComAlerta()
        {
            foreach (DictionaryEntry entrada in _equipamentos)
            {
                if (entrada.Value is Equipamento eq)
                {
                    IManutencaoAgendavel? agendavel = eq as IManutencaoAgendavel;
                    if ((agendavel is not null && agendavel.RequerIntervencao) || !eq.Ativo)
                        yield return eq;
                }
            }
        }

        public IEnumerator GetEnumerator() => _equipamentos.GetEnumerator();
    }
}
