using System;

namespace SistemaVentasPOO.Utilidades
{
    public class ValidacionException : Exception
    {
        public ValidacionException(string mensaje)
            : base(mensaje)
        {
        }
    }
}