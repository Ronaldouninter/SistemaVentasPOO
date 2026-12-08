using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using SistemaVentasPOO.Modelos;
using SistemaVentasPOO.Repositorios;
using SistemaVentasPOO.Utilidades;
using SistemaVentasPOO.Excepciones;

namespace SistemaVentasPOO.Formularios
{
    public partial class FrmUsuarios : Form
    {
        private UsuarioRepositorio repositorio =
            new UsuarioRepositorio();

        private Usuarios usuarioSeleccionado = null;

        private List<Usuarios> listaUsuarios =
            new List<Usuarios>();

        public FrmUsuarios()
        {
            InitializeComponent();

            txtNombre.KeyPress += Validaciones.SoloLetras;

            txtNombre.MaxLength = 100;
            txtUsuario.MaxLength = 50;

            dgvUsuarios.ReadOnly = true;
            dgvUsuarios.MultiSelect = false;
            dgvUsuarios.AllowUserToAddRows = false;

            dgvUsuarios.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvUsuarios.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            txtContrasena.UseSystemPasswordChar = true;

            cmbRol.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbRol.Items.Clear();
            cmbRol.Items.Add("Administrador");
            cmbRol.Items.Add("Empleado");

            cmbRol.SelectedIndex = -1;
            chkActivo.Checked = true;

            btnGuardar.Click -= btnGuardar_Click;
            btnGuardar.Click += btnGuardar_Click;

            btnModificar.Click -= btnModificar_Click;
            btnModificar.Click += btnModificar_Click;

            btnEliminar.Click -= btnEliminar_Click;
            btnEliminar.Click += btnEliminar_Click;

            btnLimpiar.Click -= btnLimpiar_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            txtBuscar.TextChanged -= txtBuscar_TextChanged;
            txtBuscar.TextChanged += txtBuscar_TextChanged;

            dgvUsuarios.CellContentClick -=
                dgvUsuarios_CellContentClick;

            dgvUsuarios.CellClick -=
                dgvUsuarios_CellContentClick;

            dgvUsuarios.CellClick +=
                dgvUsuarios_CellContentClick;

            CargarUsuarios();
        }

        private void CargarUsuarios()
        {
            try
            {
                listaUsuarios = repositorio.ObtenerTodos();

                dgvUsuarios.DataSource = null;
                dgvUsuarios.DataSource = listaUsuarios;

                OcultarContrasena();

                dgvUsuarios.ClearSelection();

                usuarioSeleccionado = null;
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void OcultarContrasena()
        {
            if (dgvUsuarios.Columns["Contrasena"] != null)
                dgvUsuarios.Columns["Contrasena"].Visible = false;
        }

        private void ValidarCampos(bool nuevo)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                txtNombre.Focus();

                throw new ValidacionException(
                    "El campo Nombre es obligatorio.");
            }

            if (!Validaciones.NombreValido(txtNombre.Text))
            {
                txtNombre.Focus();

                throw new ValidacionException(
                    "El nombre solo debe contener letras y espacios.");
            }

            if (string.IsNullOrWhiteSpace(txtUsuario.Text))
            {
                txtUsuario.Focus();

                throw new ValidacionException(
                    "El campo Usuario es obligatorio.");
            }

            if (txtUsuario.Text.Trim().Any(char.IsWhiteSpace))
            {
                txtUsuario.Focus();

                throw new ValidacionException(
                    "El usuario no debe contener espacios.");
            }

            if (txtNombre.Text.Trim().Length > 100 ||
                txtUsuario.Text.Trim().Length > 50)
            {
                throw new ValidacionException(
                    "El nombre o usuario es demasiado largo.");
            }

            if (nuevo || txtContrasena.Text.Length > 0)
            {
                if (string.IsNullOrWhiteSpace(txtContrasena.Text))
                {
                    txtContrasena.Focus();

                    throw new ValidacionException(
                        "El campo Contraseña es obligatorio.");
                }

                if (txtContrasena.Text.Length < 8)
                {
                    txtContrasena.Focus();

                    throw new ValidacionException(
                        "La contraseña debe tener al menos 8 caracteres.");
                }
            }

            if (cmbRol.SelectedIndex == -1)
            {
                cmbRol.Focus();

                throw new ValidacionException(
                    "Selecciona un rol.");
            }
        }

        private Usuarios ObtenerDatos()
        {
            return new Usuarios
            {
                Nombre = txtNombre.Text.Trim(),
                Usuario = txtUsuario.Text.Trim(),
                Contrasena = txtContrasena.Text,
                Rol = cmbRol.Text,
                Activo = chkActivo.Checked
            };
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                ValidarCampos(true);

                repositorio.Guardar(ObtenerDatos());

                MessageBox.Show(
                    "Usuario registrado correctamente.",
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarUsuarios();
                LimpiarCampos();
            }
            catch (ValidacionException ex)
            {
                MostrarAdvertencia(ex.Message);
            }
            catch (SqlException ex)
                when (ex.Number == 2627 || ex.Number == 2601)
            {
                MostrarAdvertencia(
                    "El nombre de usuario ya está registrado.");
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private bool EsUltimoAdministrador()
        {
            if (usuarioSeleccionado == null)
                return false;

            var usuarios = repositorio.ObtenerTodos();

            var actual = usuarios.FirstOrDefault(
                u => u.IdUsuario == usuarioSeleccionado.IdUsuario);

            return actual != null &&
                   actual.Activo &&
                   actual.Rol == "Administrador" &&
                   usuarios.Count(u =>
                       u.Activo && u.Rol == "Administrador") == 1;
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (usuarioSeleccionado == null)
                {
                    throw new ValidacionException(
                        "Selecciona un usuario para modificar.");
                }

                ValidarCampos(false);

                if (EsUltimoAdministrador() &&
                    (!chkActivo.Checked ||
                    cmbRol.Text != "Administrador"))
                {
                    throw new ValidacionException(
                        "Debe existir al menos un administrador activo.");
                }

                Usuarios actualizado = ObtenerDatos();

                actualizado.IdUsuario =
                    usuarioSeleccionado.IdUsuario;

                repositorio.Actualizar(actualizado);

                MessageBox.Show(
                    "Usuario modificado correctamente.",
                    "Registro actualizado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarUsuarios();
                LimpiarCampos();
            }
            catch (ValidacionException ex)
            {
                MostrarAdvertencia(ex.Message);
            }
            catch (SqlException ex)
                when (ex.Number == 2627 || ex.Number == 2601)
            {
                MostrarAdvertencia(
                    "El nombre de usuario ya está registrado.");
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (usuarioSeleccionado == null)
                {
                    throw new ValidacionException(
                        "Selecciona un usuario para desactivar.");
                }

                if (!usuarioSeleccionado.Activo)
                {
                    throw new ValidacionException(
                        "Este usuario ya se encuentra desactivado.");
                }

                if (EsUltimoAdministrador())
                {
                    throw new ValidacionException(
                        "No puedes desactivar al último administrador.");
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Deseas desactivar este usuario?",
                    "Confirmar",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta != DialogResult.Yes)
                    return;

                repositorio.Eliminar(
                    usuarioSeleccionado.IdUsuario);

                MessageBox.Show(
                    "Usuario desactivado correctamente.",
                    "Registro actualizado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarUsuarios();
                LimpiarCampos();
            }
            catch (ValidacionException ex)
            {
                MostrarAdvertencia(ex.Message);
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void dgvUsuarios_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            usuarioSeleccionado =
                dgvUsuarios.Rows[e.RowIndex].DataBoundItem
                as Usuarios;

            if (usuarioSeleccionado == null)
                return;

            txtNombre.Text = usuarioSeleccionado.Nombre;
            txtUsuario.Text = usuarioSeleccionado.Usuario;

            txtContrasena.Clear();

            cmbRol.SelectedItem = usuarioSeleccionado.Rol;

            chkActivo.Checked = usuarioSeleccionado.Activo;
        }

        private void txtBuscar_TextChanged(
            object sender, EventArgs e)
        {
            string buscar = txtBuscar.Text.Trim().ToLower();

            var resultado = listaUsuarios.Where(u =>
                (u.Nombre ?? "").ToLower().Contains(buscar) ||
                (u.Usuario ?? "").ToLower().Contains(buscar) ||
                (u.Rol ?? "").ToLower().Contains(buscar)
            ).ToList();

            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = resultado;

            OcultarContrasena();

            dgvUsuarios.ClearSelection();

            usuarioSeleccionado = null;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtUsuario.Clear();
            txtContrasena.Clear();
            txtBuscar.Clear();

            cmbRol.SelectedIndex = -1;
            chkActivo.Checked = true;

            usuarioSeleccionado = null;

            dgvUsuarios.ClearSelection();

            txtNombre.Focus();
        }

        private void MostrarAdvertencia(string mensaje)
        {
            MessageBox.Show(
                mensaje,
                "Advertencia",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private void MostrarError(string mensaje)
        {
            MessageBox.Show(
                mensaje,
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}