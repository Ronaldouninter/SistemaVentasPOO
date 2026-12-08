using System;
using System.Windows.Forms;
using SistemaVentasPOO.Modelos;
using SistemaVentasPOO.Repositorios;
using SistemaVentasPOO.Datos;
using SistemaVentasPOO.Utilidades;
using SistemaVentasPOO.Excepciones;


namespace SistemaVentasPOO.Formularios
{
    public partial class FrmClientes : Form
    {
        private ClienteRepositorio repositorio =
            new ClienteRepositorio();

        private Cliente clienteSeleccionado = null;

        public FrmClientes()
        {
            InitializeComponent();

            txtNombre.KeyPress += Validaciones.SoloLetras;

            txtTelefono.KeyPress += Validaciones.SoloNumeros;
            txtTelefono.MaxLength = 10;

            txtCorreo.KeyPress += Validaciones.SoloCorreo;
            txtCorreo.MaxLength = 100;

            dgvClientes.ReadOnly = true;

            dgvClientes.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvClientes.MultiSelect = false;
            dgvClientes.AllowUserToAddRows = false;

            dgvClientes.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            CargarClientes();
        }

        private void ValidarCampos()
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
                    "El nombre solo debe contener letras y espacios.\nEjemplo: Juan Pérez");
            }

            if (string.IsNullOrWhiteSpace(txtTelefono.Text))
            {
                txtTelefono.Focus();

                throw new ValidacionException(
                    "El campo Teléfono es obligatorio.");
            }

            if (!Validaciones.TelefonoValido(txtTelefono.Text))
            {
                txtTelefono.Focus();

                throw new ValidacionException(
                    "El teléfono debe contener exactamente 10 números.\nEjemplo: 7771234567");
            }

            if (string.IsNullOrWhiteSpace(txtCorreo.Text))
            {
                txtCorreo.Focus();

                throw new ValidacionException(
                    "El campo Correo es obligatorio.");
            }

            if (!Validaciones.CorreoValido(txtCorreo.Text))
            {
                txtCorreo.Focus();

                throw new ValidacionException(
                    "Ingresa un correo válido.\nEjemplo: usuario@gmail.com");
            }

            if (string.IsNullOrWhiteSpace(txtDireccion.Text))
            {
                txtDireccion.Focus();

                throw new ValidacionException(
                    "El campo Dirección es obligatorio.\nEjemplo: Calle Morelos #25");
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                ValidarCampos();

                Cliente nuevoCliente = new Cliente
                {
                    Nombre = txtNombre.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim()
                };

                repositorio.Guardar(nuevoCliente);

                MessageBox.Show(
                    "Cliente guardado correctamente.",
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarClientes();
                LimpiarCampos();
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
                    "Error al guardar: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (clienteSeleccionado == null)
                {
                    throw new ValidacionException(
                        "Selecciona un cliente para modificar.");
                }

                ValidarCampos();

                Cliente clienteActualizado = new Cliente
                {
                    IdCliente = clienteSeleccionado.IdCliente,
                    Nombre = txtNombre.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Correo = txtCorreo.Text.Trim(),
                    Direccion = txtDireccion.Text.Trim()
                };

                repositorio.Modificar(clienteActualizado);

                MessageBox.Show(
                    "Cliente modificado correctamente.",
                    "Registro actualizado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarClientes();
                LimpiarCampos();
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
                    "Error al modificar: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (clienteSeleccionado == null)
                {
                    throw new ValidacionException(
                        "Selecciona un cliente para eliminar.");
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Seguro que deseas eliminar este cliente?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (respuesta != DialogResult.Yes)
                    return;

                repositorio.Eliminar(
                    clienteSeleccionado.IdCliente);

                MessageBox.Show(
                    "Cliente eliminado correctamente.",
                    "Registro eliminado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarClientes();
                LimpiarCampos();
            }
            catch (ValidacionException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Microsoft.Data.SqlClient.SqlException ex)
                when (ex.Number == 547)
            {
                MessageBox.Show(
                    "No puedes eliminar este cliente porque tiene vehículos o ventas registrados.",
                    "Advertencia",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al eliminar: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtDireccion.Clear();

            clienteSeleccionado = null;

            dgvClientes.ClearSelection();

            txtNombre.Focus();
        }

        private void CargarClientes()
        {
            try
            {
                dgvClientes.DataSource = null;

                dgvClientes.DataSource =
                    repositorio.ObtenerTodos();

                dgvClientes.AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill;

                dgvClientes.ClearSelection();

                clienteSeleccionado = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar clientes: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void dgvClientes_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            clienteSeleccionado =
                dgvClientes.Rows[e.RowIndex].DataBoundItem
                as Cliente;

            if (clienteSeleccionado == null)
                return;

            txtNombre.Text = clienteSeleccionado.Nombre;
            txtTelefono.Text = clienteSeleccionado.Telefono;
            txtCorreo.Text = clienteSeleccionado.Correo;
            txtDireccion.Text = clienteSeleccionado.Direccion;
        }

        private void dgvClientes_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            dgvClientes_CellClick(sender, e);
        }

        private void btnProbarConexion_Click(object sender, EventArgs e)
        {
            try
            {
                string informacion =
                    ConexionBD.ObtenerInformacionServidor();

                MessageBox.Show(
                    "Conexión exitosa.\n\n" + informacion,
                    "Conexión a base de datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error de conexión:\n" + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}