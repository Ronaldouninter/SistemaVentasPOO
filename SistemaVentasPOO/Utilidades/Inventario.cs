using System;
using System.Collections.Generic;
using System.Linq;
using SistemaVentasPOO.Modelos;
using SistemaVentasPOO.Excepciones;

namespace SistemaVentasPOO.Utilidades
{
    public class Inventario
    {
        private Dictionary<int, Productos> productos =
            new Dictionary<int, Productos>();

        public void Cargar(List<Productos> lista)
        {
            productos.Clear();

            foreach (Productos producto in lista)
            {
                productos[producto.IdProducto] = producto;
            }
        }

        public Productos BuscarPorId(int id)
        {
            Productos producto;

            if (productos.TryGetValue(id, out producto))
                return producto;

            throw new DatosInvalidosException(
                "El producto no existe.");
        }

        public List<Productos> BuscarPorNombre(string nombre)
        {
            return productos.Values
                .Where(p => p.Nombre.IndexOf(
                    nombre,
                    StringComparison.OrdinalIgnoreCase) >= 0)
                .ToList();
        }

        public List<Productos> ObtenerStockBajo()
        {
            return productos.Values
                .Where(p => p.Stock <= 5)
                .OrderBy(p => p.Stock)
                .ToList();
        }

        public List<Productos> OrdenarPorNombre()
        {
            return productos.Values
                .OrderBy(p => p.Nombre)
                .ToList();
        }

        public List<Productos> OrdenarPorPrecio()
        {
            return productos.Values
                .OrderBy(p => p.Precio)
                .ToList();
        }

        public List<Productos> ObtenerTodos()
        {
            return productos.Values.ToList();
        }
    }
}