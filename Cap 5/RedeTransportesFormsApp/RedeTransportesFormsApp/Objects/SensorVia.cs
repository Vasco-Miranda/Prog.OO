using RedeTransportesFormsApp.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeTransportesFormsApp.Objects
{
    public sealed class SensorVia : Equipamento, IManutencaoAgendavel, IRelatorioEstado
    {
        public override string TipoDescricao => "Sensor de Via";

        public bool RequerIntervencao => Temperatura > 75.0 || !Ativo;

        public int ContagemVeiculos { get; private set; }

        public SensorVia(string codigo, double temperaturaInicial, int contagemInicial = 0) : 
            base(codigo, temperaturaInicial)
        {
            ContagemVeiculos = contagemInicial >= 0 ? contagemInicial : 0;
        }

        public void RegistarPassagem(int quantidade = 1)
        {
            if (quantidade > 0)
                ContagemVeiculos += quantidade;
        }

        public override string Diagnosticar() =>
        RequerIntervencao
            ? $"Alerta em {Codigo}: sobreaquecimento ou inatividade detetada."
            : $"OK em {Codigo}: {ContagemVeiculos} veículos contabilizados.";

        public string AgendarManutencao(string tecnico)
        {
            Ativo = false;
            return $"Manutenção agendada para {Codigo} (Técnico: {tecnico}).";
        }

        public string GerarLinhaResumo() =>
            $"SENSOR;{Codigo};{Ativo};{Temperatura:F1};{ContagemVeiculos}";
    }
}
