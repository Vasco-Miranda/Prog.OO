using System;
using System.Collections.Generic;
using System.Text;

namespace DispositivoFormsApp
{
    internal class Lampada: IRegulavel
    {
        public string Nome { get; private set; }

        public bool Ligado { get; private set; }

        public int Nivel { get; private set; }

        public void Ligar()
        {
            Ligado = true;
        }

        public void Desligar()
        {
            Ligado = false;
        }

        public void AumentarNivel()
        {
            if (Ligado && (Nivel < 5))
                Nivel++;
        }

        public void DiminuirNivel()
        {
            if (Ligado && (Nivel > 0))
                Nivel--;
        }
    }

    internal class Ventoinha: IRegulavel
    {
        public string Nome { get; private set; }

        public bool Ligado { get; private set; }

        public int Nivel { get; private set; }

        public void Ligar()
        {
            Ligado = true;
        }

        public void Desligar()
        {
            Ligado = false;
        }

        public void AumentarNivel()
        {
            if (Nivel < 10)
                Nivel++;
        }

        public void DiminuirNivel()
        {
            if (Nivel > 0)
                Nivel--;
        }

    }

    internal class Cafeteira: IDispositivo
    {
        public string Nome { get; private set; }

        public bool Ligado { get; private set; }

        public void Ligar()
        {
            Ligado = true;
        }

        public void Desligar()
        {
            Ligado = false;
        }

    }

}
