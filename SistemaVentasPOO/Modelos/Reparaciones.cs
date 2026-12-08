using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SistemaVentasPOO.Modelos
{
    public class Reparaciones
    {
        public int IdReparacion { get; set; }
        public int IdVehiculo { get; set; }
        public int IdMecanico { get; set; }
        public string Descripcion { get; set; }
        public DateTime FechaIngreso { get; set; }
        public decimal Costo { get; set; }
        public string Estado { get; set; }
    }
}
