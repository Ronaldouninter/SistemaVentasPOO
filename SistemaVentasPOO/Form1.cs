using System;
using System.Windows.Forms;
using SistemaVentasPOO.Formularios;
using SistemaVentasPOO.Utilidades;

namespace SistemaVentasPOO
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            this.IsMdiContainer = true;

            ConfigurarPermisos();
        }

        private void AbrirFormulario<T>() where T : Form, new()
        {
            foreach (Form formulario in this.MdiChildren)
            {
                if (formulario is T)
                {
                    formulario.Activate();
                    return;
                }
            }

            T ventana = new T();

            ventana.MdiParent = this;
            ventana.StartPosition = FormStartPosition.CenterScreen;
            ventana.Show();
        }

        private void ConfigurarPermisos()
        {
            if (Sesion.UsuarioActual == null)
            {
                usuariosToolStripMenuItem.Enabled = false;
                return;
            }

            this.Text = "Taller Mecánico - " +
                Sesion.UsuarioActual.Nombre + " - " +
                Sesion.UsuarioActual.Rol;

            usuariosToolStripMenuItem.Visible =
                Sesion.EsAdministrador;

            mECANICOSToolStripMenuItem.Visible =
                Sesion.EsAdministrador;

            pRODUCTOSToolStripMenuItem.Visible =
                Sesion.EsAdministrador;

            directorioToolStripMenuItem.Visible =
                Sesion.EsAdministrador;

            inventarioToolStripMenuItem.Visible =
                Sesion.EsAdministrador;

            resumenToolStripMenuItem.Visible =
                Sesion.EsAdministrador;

            rEPORTESToolStripMenuItem1.Visible =
                Sesion.EsAdministrador;
        }

        private void cLIENTESToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            AbrirFormulario<FrmClientes>();
        }

        private void mECANICOSToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            if (!Sesion.EsAdministrador)
                return;

            AbrirFormulario<FrmMecanicos>();
        }

        private void rEPORTESToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            if (!Sesion.EsAdministrador)
                return;

            AbrirFormulario<FrmReportes>();
        }

        private void rEPARACIONESToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            AbrirFormulario<FrmReparaciones>();
        }

        private void pRODUCTOSToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            if (!Sesion.EsAdministrador)
                return;

            AbrirFormulario<FrmProductos>();
        }

        private void vENTASToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            AbrirFormulario<FrmVentas>();
        }

        private void usuariosToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            if (!Sesion.EsAdministrador)
                return;

            AbrirFormulario<FrmUsuarios>();
        }

        private void directorioToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            if (!Sesion.EsAdministrador)
                return;

            AbrirFormulario<FrmPersonal>();
        }

        private void inventarioToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            if (!Sesion.EsAdministrador)
                return;

            AbrirFormulario<FrmInventario>();
        }

        private void resumenToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            if (!Sesion.EsAdministrador)
                return;

            AbrirFormulario<FrmResumen>();
        }

        private void rEPORTESToolStripMenuItem1_Click(
            object sender, EventArgs e)
        {
            if (!Sesion.EsAdministrador)
                return;

            AbrirFormulario<FrmReportes>();
        }

        private void historialVentasToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            AbrirFormulario<FrmHistorialVentas>();
        }

        private void vEHICULOSToolStripMenuItem_Click(
            object sender, EventArgs e)
        {
            AbrirFormulario<FrmVehiculos>();
        }
    }
}