namespace SistemaVentasPOO.Modelos
{
    public class Cliente : Persona
    {
        public int IdCliente { get; set; }
        public string Telefono { get; set; }
        public string Direccion { get; set; }

        public override string ObtenerInformacion()
        {
            return "Cliente: " + Nombre + " | Teléfono: " + Telefono;
        }
    }
}