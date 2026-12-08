namespace SistemaVentasPOO.Modelos
{
    public class ResumenTaller
    {
        public int TotalClientes { get; set; }
        public int TotalVehiculos { get; set; }
        public int TotalMecanicos { get; set; }
        public int TotalProductos { get; set; }
        public int ReparacionesPendientes { get; set; }
        public int TotalVentas { get; set; }
        public decimal IngresosTotales { get; set; }
        public int ProductosStockBajo { get; set; }
    }
}