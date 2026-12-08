namespace SistemaVentasPOO.Modelos
{
    public class Mecanicos : Persona
    {
        public int IdMecanico { get; set; }
        public string Telefono { get; set; }
        public string Especialidad { get; set; }

        public override string ObtenerInformacion()
        {
            return "Mecánico: " + Nombre +
                   " | Especialidad: " + Especialidad;
        }
    }
}