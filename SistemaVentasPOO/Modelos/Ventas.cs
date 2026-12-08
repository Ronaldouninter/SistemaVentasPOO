using System;
using System.Collections.Generic;
using System.Linq;

namespace SistemaVentasPOO.Modelos
{
    public class Ventas
    {
        public int IdVenta { get; set; }
        public int IdCliente { get; set; }
        public DateTime Fecha { get; set; }

        public List<DetalleVenta> Detalles { get; set; }
            = new List<DetalleVenta>();

        public decimal Total
        {
            get
            {
                return Detalles.Sum(d => d.Subtotal);
            }
        }
    }
}