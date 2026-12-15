using System;
using System.Collections.Generic;
using System.Text;

namespace RedeTransportesFormsApp.Objects
{
    public class CodigoEquipamento
    {
        public string Codigo { get; private set; }

        public CodigoEquipamento(string codigo)
        {
            if (!string.IsNullOrWhiteSpace(codigo))
                this.Codigo = codigo.Trim().ToUpperInvariant();
            else
                throw new ArgumentException("Código não pode estar vazio");
        }

        public override bool Equals(object? obj)
        {
            if (obj is CodigoEquipamento)
            {
                return Equals(obj as CodigoEquipamento);
            } else
            {
                return false;
            }
        }

        public bool Equals(CodigoEquipamento? obj)
        {
            return this.Codigo == obj.Codigo;
        }

        public override int GetHashCode()
        {
            return Codigo.GetHashCode();
        }
    }
}
