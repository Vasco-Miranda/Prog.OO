using System;
using System.Collections.Generic;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace AgendaTelefonicaFormsApp
{
    internal class NomeDoContacto
    {
        private int numero;
        private string nome;

        public string Nome 
        { 
            get { return nome; } 
        }

        public int Numero 
        { 
            get { return numero; } 
        }

        public NomeDoContacto(string nome)
        {
            this.nome = nome;
        }

        public NomeDoContacto(int numero, string nome) 
        { 
            this.numero = numero;
            this.nome = nome; 
        }

        public override int GetHashCode()
        {
            return nome.GetHashCode();
        }

        public override bool Equals(object? obj)
        {
            return  (obj is NomeDoContacto) && Equals((NomeDoContacto)obj);
        }

        public bool Equals(NomeDoContacto other)
        {
            return this.nome == other.nome;
        }
    }

    
}
