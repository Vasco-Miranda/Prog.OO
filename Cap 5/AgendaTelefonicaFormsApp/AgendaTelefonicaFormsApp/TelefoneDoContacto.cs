using System;
using System.Collections.Generic;
using System.Text;

namespace AgendaTelefonicaFormsApp
{
    internal class TelefoneDoContacto
    {
        private int numero;

        private string nome;

        public int Numero
        {
            get { return numero; }
        }

        public string Nome
        {
            get { return nome; }
        }

        public TelefoneDoContacto(int numero)
        {
            this.numero = numero;
        }

        public TelefoneDoContacto(int numero, string nome) 
        {
            this.numero = numero;
            this.nome = nome;
        }

        public override int GetHashCode()
        {
            return numero.GetHashCode();
        }

        public override bool Equals(object? obj)
        {
            return (obj is TelefoneDoContacto) && Equals((TelefoneDoContacto)obj);
        }

        public bool Equals(TelefoneDoContacto obj)
        {
            return this.numero == obj.numero;
        }
    }
}
