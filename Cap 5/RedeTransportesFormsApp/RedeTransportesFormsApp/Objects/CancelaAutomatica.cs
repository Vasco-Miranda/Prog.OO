using RedeTransportesFormsApp.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace RedeTransportesFormsApp.Objects
{
    public sealed class CancelaAutomatica : Equipamento, IRelatorioEstado
    {
        public bool Aberta { get; private set; }

        public CancelaAutomatica(string codigo, double temperaturaInicial, bool aberta = false)
            : base(codigo, temperaturaInicial)
        {
            Aberta = aberta;
        }

        public override string TipoDescricao => "Cancela Automática";

        public void AlternarEstado() => Aberta = !Aberta;

        public override string Diagnosticar() =>
            $"Cancela {Codigo}: {(Aberta ? "Aberta" : "Fechada")} | Temp: {Temperatura:F1} ºC.";

        public override string ResumoEstado() =>
            $"{base.ResumoEstado()} | Estado: {(Aberta ? "Aberta" : "Fechada")}";

        public string GerarLinhaResumo() =>
            $"CANCELA;{Codigo};{Ativo};{Temperatura:F1};{(Aberta ? "ABERTA" : "FECHADA")}";
    }
}
