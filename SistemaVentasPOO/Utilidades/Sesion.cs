using SistemaVentasPOO.Modelos;

namespace SistemaVentasPOO.Utilidades
{
    public static class Sesion
    {
        public static Usuarios UsuarioActual { get; set; }

        public static bool EsAdministrador
        {
            get
            {
                return UsuarioActual != null &&
                       UsuarioActual.Rol == "Administrador";
            }
        }
    }
}