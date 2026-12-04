using System;
using System.Collections.Generic;
using System.Text;

namespace EduLib
{
    public class RegraNegocioException : Exception
    {
        public RegraNegocioException(string mensagem) : base(mensagem) { }
    }
}
