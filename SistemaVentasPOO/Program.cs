using System;
using System.Windows.Forms;
using SistemaVentasPOO.Formularios;
using SistemaVentasPOO.Utilidades;

namespace SistemaVentasPOO
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            using (FrmLogin login = new FrmLogin())
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return;

                Sesion.UsuarioActual =
                    login.UsuarioAutenticado;
            }

            Application.Run(new Form1());
        }
    }
}