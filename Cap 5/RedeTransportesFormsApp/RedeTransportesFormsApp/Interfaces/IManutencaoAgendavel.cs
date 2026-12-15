using System;
using System.Collections.Generic;
using System.Text;

namespace RedeTransportesFormsApp.Interfaces
{
    internal interface IManutencaoAgendavel
    {
        public bool RequerIntervencao { get; }

        public string AgendarManutencao(string tecnico);
    }
}
