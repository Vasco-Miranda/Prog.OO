using System;
using System.Collections.Generic;
using System.Text;

namespace BalcaoFormsApp
{
    enum TipoSenha
    {
        Normal,
        Prioritária
    }
    internal class Senha
    {
        public TipoSenha Tipo { get; set; }
        public int Numero {  get; set; }

        public static int proxNum = 0;

        public Senha(TipoSenha tipo)
        {
            Tipo = tipo;
            proxNum++;
            Numero = proxNum;
        }
    }
}
