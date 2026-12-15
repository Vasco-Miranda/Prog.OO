using System;
using System.Collections.Generic;
using System.Text;

namespace DispositivoFormsApp
{
    internal interface IDispositivo
    {
        string Nome { get; }
        bool Ligado { get; }
        void Ligar();
        void Desligar();
    }

    internal interface IRegulavel : IDispositivo
    {
        int Nivel { get; }
        void AumentarNivel();
        void DiminuirNivel();
    }
}
