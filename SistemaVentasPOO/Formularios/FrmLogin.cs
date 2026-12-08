using System;
using System.Windows.Forms;
using SistemaVentasPOO.Excepciones;
using SistemaVentasPOO.Modelos;
using SistemaVentasPOO.Repositorios;
using SistemaVentasPOO.Utilidades;

namespace SistemaVentasPOO.Formularios
{
    public partial class FrmLogin : Form
    {
        private UsuarioRepositorio repositorio =
            new UsuarioRepositorio();

        public Usuarios UsuarioAutenticado { get; private set; }

        public FrmLogin()
        {
            InitializeComponent();

            txtContrasena.UseSystemPasswordChar = true;

            txtUsuario.MaxLength = 50;

            this.StartPosition =
                FormStartPosition.CenterScreen;

            this.AcceptButton = btnIngresar;
            this.CancelButton = btnSalir;

            btnIngresar.DialogResult = DialogResult.None;

            btnIngresar.Click -= btnIngresar_Click;
            btnIngresar.Click += btnIngresar_Click;

            btnSalir.Click -= btnSalir_Click;
            btnSalir.Click += btnSalir_Click;

            chkMostrar.CheckedChanged -=
                chkMostrar_CheckedChanged;

            chkMostrar.CheckedChanged +=
                chkMostrar_CheckedChanged;
        }

        private void ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                txtUsuario.Focus();

                throw new ValidacionException(
                    "El campo Usuario es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                txtContrasena.Focus();

                throw new ValidacionException(
                    "El campo Contraseña es obligatorio.");
            }
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            try
            {
                ValidarCampos();

                Usuarios usuario = repositorio.IniciarSesion(
                    txtUsuario.Text.Trim(),
                    txtContrasena.Text);

                if (usuario == null || !usuario.Activo)
                {
                    txtContrasena.Clear();
                    txtContrasena.Focus();

                    throw new ValidacionException(
                        "Usuario o contraseña incorrectos.");
                }

                UsuarioAutenticado = usuario;

                MessageBox.Show(
                    "Bienvenido " + usuario.Nombre,
                    "Inicio de sesión exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ValidacionException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo iniciar sesión.\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void chkMostrar_CheckedChanged(
            object sender, EventArgs e)
        {
            txtContrasena.UseSystemPasswordChar =
                !chkMostrar.Checked;
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}