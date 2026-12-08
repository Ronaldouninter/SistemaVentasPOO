using System;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using SistemaVentasPOO.Datos;
using SistemaVentasPOO.Modelos;

namespace SistemaVentasPOO.Repositorios
{
    public class ResumenRepositorio
    {
        private async Task<int> ConsultarEntero(string consulta)
        {
            using (SqlConnection conexion =
                ConexionBD.ObtenerConexion())
            {
                await conexion.OpenAsync();

                using (SqlCommand comando =
                    new SqlCommand(consulta, conexion))
                {
                    object resultado =
                        await comando.ExecuteScalarAsync();

                    return Convert.ToInt32(resultado);
                }
            }
        }

        private async Task<decimal> ConsultarDecimal(
            string consulta)
        {
            using (SqlConnection conexion =
                ConexionBD.ObtenerConexion())
            {
                await conexion.OpenAsync();

                using (SqlCommand comando =
                    new SqlCommand(consulta, conexion))
                {
                    object resultado =
                        await comando.ExecuteScalarAsync();

                    return Convert.ToDecimal(resultado);
                }
            }
        }

        public async Task<ResumenTaller> ObtenerResumenAsync()
        {
            Task<int> clientes = ConsultarEntero(
                "SELECT COUNT(*) FROM Clientes");

            Task<int> vehiculos = ConsultarEntero(
                "SELECT COUNT(*) FROM Vehiculos");

            Task<int> mecanicos = ConsultarEntero(
                "SELECT COUNT(*) FROM Mecanicos");

            Task<int> productos = ConsultarEntero(
                "SELECT COUNT(*) FROM Productos");

            Task<int> reparaciones = ConsultarEntero(
                "SELECT COUNT(*) FROM Reparaciones " +
                "WHERE Estado = 'Pendiente'");

            Task<int> ventas = ConsultarEntero(
                "SELECT COUNT(*) FROM Ventas " +
                "WHERE Estado = 'Realizada'");

            Task<decimal> ingresos = ConsultarDecimal(
                "SELECT ISNULL(SUM(Total), 0) FROM Ventas " +
                "WHERE Estado = 'Realizada'");

            Task<int> stockBajo = ConsultarEntero(
                "SELECT COUNT(*) FROM Productos WHERE Stock <= 5");

            await Task.WhenAll(
                clientes,
                vehiculos,
                mecanicos,
                productos,
                reparaciones,
                ventas,
                ingresos,
                stockBajo);

            return new ResumenTaller
            {
                TotalClientes = await clientes,
                TotalVehiculos = await vehiculos,
                TotalMecanicos = await mecanicos,
                TotalProductos = await productos,
                ReparacionesPendientes = await reparaciones,
                TotalVentas = await ventas,
                IngresosTotales = await ingresos,
                ProductosStockBajo = await stockBajo
            };
        }
    }
}