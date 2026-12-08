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
    public partial class FrmVehiculos : Form
    {
        private VehiculoRepositorio repositorio =
            new VehiculoRepositorio();

        private ClienteRepositorio clienteRepositorio =
            new ClienteRepositorio();

        private Vehiculo vehiculoSeleccionado = null;

        private List<Vehiculo> vehiculos =
            new List<Vehiculo>();

        private List<Cliente> clientes =
            new List<Cliente>();

        public FrmVehiculos()
        {
            InitializeComponent();

            txtPlacas.MaxLength = 7;
            txtPlacas.CharacterCasing = CharacterCasing.Upper;

            dgvVehiculos.ReadOnly = true;
            dgvVehiculos.MultiSelect = false;
            dgvVehiculos.AllowUserToAddRows = false;

            dgvVehiculos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvVehiculos.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            cmbClientes.DropDownStyle =
                ComboBoxStyle.DropDownList;

            nudAnio.Minimum = 1900;
            nudAnio.Maximum = 2100;
            nudAnio.Value = DateTime.Now.Year;

            txtMarca.MaxLength = 50;
            txtModelo.MaxLength = 50;
            txtColor.MaxLength = 30;

            CargarClientes();
            CargarVehiculos();
        }

        private void CargarClientes()
        {
            try
            {
                clientes = clienteRepositorio.ObtenerTodos();

                cmbClientes.DisplayMember = "Nombre";
                cmbClientes.ValueMember = "IdCliente";
                cmbClientes.DataSource = clientes;
                cmbClientes.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message);
            }
        }

        private void CargarVehiculos()
        {
            try
            {
                vehiculos = repositorio.ObtenerTodos();
                MostrarVehiculos(vehiculos);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar vehículos: " + ex.Message);
            }
        }

        private void MostrarVehiculos(List<Vehiculo> lista)
        {
            dgvVehiculos.DataSource = null;

            dgvVehiculos.DataSource = lista.Select(v => new
            {
                v.IdVehiculo,

                Cliente = clientes
                    .Where(c => c.IdCliente == v.IdCliente)
                    .Select(c => c.Nombre)
                    .FirstOrDefault(),

                v.Marca,
                v.Modelo,
                v.Anio,
                v.Placas,
                v.Color
            }).ToList();

            dgvVehiculos.ClearSelection();
            vehiculoSeleccionado = null;
        }

        private void ValidarCampos()
        {
            if (cmbClientes.SelectedIndex == -1)
            {
                cmbClientes.Focus();
                throw new ValidacionException(
                    "Selecciona un cliente.");
            }

            if (string.IsNullOrWhiteSpace(txtMarca.Text))
            {
                txtMarca.Focus();
                throw new ValidacionException(
                    "El campo Marca es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(txtModelo.Text))
            {
                txtModelo.Focus();
                throw new ValidacionException(
                    "El campo Modelo es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(nudAnio.Text))
            {
                nudAnio.Focus();
                throw new ValidacionException(
                    "El campo Año es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(txtPlacas.Text))
            {
                txtPlacas.Focus();
                throw new ValidacionException(
                    "El campo Placas es obligatorio.");
            }

            if (!Validaciones.PlacasValidas(txtPlacas.Text))
            {
                txtPlacas.Focus();
                throw new ValidacionException(
                    "Las placas deben contener 3 letras, un guion y 3 números.\nEjemplo: ADD-123");
            }

            if (string.IsNullOrWhiteSpace(txtColor.Text))
            {
                txtColor.Focus();
                throw new ValidacionException(
                    "El campo Color es obligatorio.");
            }
        }

        private Vehiculo ObtenerDatos()
        {
            ValidarCampos();

            return new Vehiculo
            {
                IdCliente = Convert.ToInt32(
                    cmbClientes.SelectedValue),

                Marca = txtMarca.Text.Trim(),
                Modelo = txtModelo.Text.Trim(),
                Anio = Convert.ToInt32(nudAnio.Value),
                Placas = txtPlacas.Text.Trim().ToUpper(),
                Color = txtColor.Text.Trim()
            };
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Vehiculo vehiculo = ObtenerDatos();

                if (vehiculos.Any(v =>
                    string.Equals(v.Placas, vehiculo.Placas,
                    StringComparison.OrdinalIgnoreCase)))
                {
                    throw new ValidacionException(
                        "Las placas ya están registradas.");
                }

                repositorio.Guardar(vehiculo);

                MessageBox.Show(
                    "Vehículo guardado correctamente.",
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarCampos();
                CargarVehiculos();
            }
            catch (ValidacionException ex)
            {
                MostrarAdvertencia(ex.Message);
            }
            catch (SqlException ex)
                when (ex.Number == 2627 || ex.Number == 2601)
            {
                MostrarAdvertencia(
                    "Las placas ya están registradas.");
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (vehiculoSeleccionado == null)
                {
                    throw new ValidacionException(
                        "Selecciona un vehículo para modificar.");
                }

                Vehiculo vehiculo = ObtenerDatos();

                vehiculo.IdVehiculo =
                    vehiculoSeleccionado.IdVehiculo;

                if (vehiculos.Any(v =>
                    v.IdVehiculo != vehiculo.IdVehiculo &&
                    string.Equals(v.Placas, vehiculo.Placas,
                    StringComparison.OrdinalIgnoreCase)))
                {
                    throw new ValidacionException(
                        "Las placas ya están registradas.");
                }

                repositorio.Modificar(vehiculo);

                MessageBox.Show(
                    "Vehículo modificado correctamente.",
                    "Registro actualizado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarCampos();
                CargarVehiculos();
            }
            catch (ValidacionException ex)
            {
                MostrarAdvertencia(ex.Message);
            }
            catch (SqlException ex)
                when (ex.Number == 2627 || ex.Number == 2601)
            {
                MostrarAdvertencia(
                    "Las placas ya están registradas.");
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
                if (vehiculoSeleccionado == null)
                {
                    throw new ValidacionException(
                        "Selecciona un vehículo para eliminar.");
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Deseas eliminar este vehículo?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (respuesta != DialogResult.Yes)
                    return;

                repositorio.Eliminar(
                    vehiculoSeleccionado.IdVehiculo);

                MessageBox.Show(
                    "Vehículo eliminado correctamente.",
                    "Registro eliminado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarCampos();
                CargarVehiculos();
            }
            catch (ValidacionException ex)
            {
                MostrarAdvertencia(ex.Message);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MostrarAdvertencia(
                    "No se puede eliminar porque tiene reparaciones registradas.");
            }
            catch (Exception ex)
            {
                MostrarError(ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            cmbClientes.SelectedIndex = -1;

            txtMarca.Clear();
            txtModelo.Clear();
            txtPlacas.Clear();
            txtColor.Clear();
            txtBuscar.Clear();

            nudAnio.Value = DateTime.Now.Year;

            vehiculoSeleccionado = null;

            dgvVehiculos.ClearSelection();
            cmbClientes.Focus();
        }

        private void dgvVehiculos_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            int id = Convert.ToInt32(
                dgvVehiculos.Rows[e.RowIndex]
                .Cells["IdVehiculo"].Value);

            vehiculoSeleccionado = vehiculos
                .FirstOrDefault(v => v.IdVehiculo == id);

            if (vehiculoSeleccionado == null)
                return;

            cmbClientes.SelectedValue =
                vehiculoSeleccionado.IdCliente;

            txtMarca.Text = vehiculoSeleccionado.Marca;
            txtModelo.Text = vehiculoSeleccionado.Modelo;
            txtPlacas.Text = vehiculoSeleccionado.Placas;
            txtColor.Text = vehiculoSeleccionado.Color;

            nudAnio.Value = Math.Max(
                nudAnio.Minimum,
                Math.Min(nudAnio.Maximum,
                vehiculoSeleccionado.Anio));
        }

        private void dgvVehiculos_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            dgvVehiculos_CellClick(sender, e);
        }

        private void txtBuscar_TextChanged(
            object sender, EventArgs e)
        {
            string texto = txtBuscar.Text.Trim().ToLower();

            var resultado = vehiculos.Where(v =>
                (v.Marca ?? "").ToLower().Contains(texto) ||
                (v.Modelo ?? "").ToLower().Contains(texto) ||
                (v.Placas ?? "").ToLower().Contains(texto) ||
                clientes.Any(c =>
                    c.IdCliente == v.IdCliente &&
                    (c.Nombre ?? "").ToLower().Contains(texto))
            ).ToList();

            MostrarVehiculos(resultado);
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