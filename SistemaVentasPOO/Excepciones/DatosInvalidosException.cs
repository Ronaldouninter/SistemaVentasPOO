using System;

namespace SistemaVentasPOO.Excepciones
{
    public class DatosInvalidosException : Exception
    {
        public DatosInvalidosException(string mensaje)
            : base(mensaje)
        {
        }
    }
}