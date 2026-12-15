using System;
using System.Collections.Generic;
using System.Text;

namespace RedeTransportesFormsApp.Objects
{
    public abstract class Equipamento
    {
        private double _temperatura;

        public CodigoEquipamento Codigo { get; }
        public abstract string TipoDescricao { get; }
        public bool Ativo { get; set; } = true;

        public double Temperatura
        {
            get => _temperatura;
            set
            {
                if (value < -40 || value > 120)
                    throw new ArgumentOutOfRangeException(nameof(value), "Temperatura fora do intervalo operacional.");
                _temperatura = value;
            }
        }

        protected Equipamento(string codigo, double temperaturaInicial)
        {
            Codigo = new CodigoEquipamento(codigo);
            Temperatura = temperaturaInicial;
        }

        public abstract string Diagnosticar();

        public virtual string ResumoEstado() => 
            $"{TipoDescricao} [{Codigo}] | Ativo: {Ativo} | Temp: {Temperatura:F1} ºC";

        public override string ToString()
        {
            return ResumoEstado();
        }
    }
}
