using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Globalization;
using SistemaVentasPOO.Modelos;
using SistemaVentasPOO.Repositorios;
using SistemaVentasPOO.Utilidades;
using SistemaVentasPOO.Excepciones;

namespace SistemaVentasPOO.Formularios
{
    public partial class FrmReparaciones : Form
    {
        private ReparacionRepositorio repositorio =
            new ReparacionRepositorio();

        private VehiculoRepositorio vehiculoRepositorio =
            new VehiculoRepositorio();

        private MecanicoRepositorio mecanicoRepositorio =
            new MecanicoRepositorio();

        private Reparaciones reparacionSeleccionada = null;

        private List<Reparaciones> listaReparaciones =
            new List<Reparaciones>();

        public FrmReparaciones()
        {
            InitializeComponent();

            txtCosto.KeyPress += Validaciones.SoloDecimales;
            txtDescripcion.MaxLength = 300;

            this.Text = "Registro de reparaciones";

            dgvReparaciones.ReadOnly = true;
            dgvReparaciones.MultiSelect = false;
            dgvReparaciones.AllowUserToAddRows = false;

            dgvReparaciones.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvReparaciones.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            cmbVehiculo.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbMecanico.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbEstado.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbEstado.Items.Clear();

            cmbEstado.Items.Add("Pendiente");
            cmbEstado.Items.Add("En proceso");
            cmbEstado.Items.Add("Terminada");

            cmbEstado.SelectedIndex = -1;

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

            dgvReparaciones.CellContentClick -=
                dgvReparaciones_CellContentClick;

            dgvReparaciones.CellClick -=
                dgvReparaciones_CellContentClick;

            dgvReparaciones.CellClick +=
                dgvReparaciones_CellContentClick;

            CargarVehiculos();
            CargarMecanicos();
            CargarReparaciones();
        }

        private void CargarVehiculos()
        {
            try
            {
                var vehiculos = vehiculoRepositorio.ObtenerTodos()
                    .Select(v => new
                    {
                        v.IdVehiculo,

                        Nombre = v.Marca + " " + v.Modelo +
                                 " - " + v.Placas
                    }).ToList();

                cmbVehiculo.DisplayMember = "Nombre";
                cmbVehiculo.ValueMember = "IdVehiculo";
                cmbVehiculo.DataSource = vehiculos;
                cmbVehiculo.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MostrarError(
                    "Error al cargar vehículos: " + ex.Message);
            }
        }

        private void CargarMecanicos()
        {
            try
            {
                cmbMecanico.DisplayMember = "Nombre";
                cmbMecanico.ValueMember = "IdMecanico";

                cmbMecanico.DataSource =
                    mecanicoRepositorio.ObtenerTodos();

                cmbMecanico.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MostrarError(
                    "Error al cargar mecánicos: " + ex.Message);
            }
        }

        private void CargarReparaciones()
        {
            try
            {
                listaReparaciones = repositorio.ObtenerTodos();

                dgvReparaciones.DataSource = null;
                dgvReparaciones.DataSource = listaReparaciones;
                dgvReparaciones.ClearSelection();

                reparacionSeleccionada = null;
            }
            catch (Exception ex)
            {
                MostrarError(
                    "Error al cargar reparaciones: " + ex.Message);
            }
        }

        private void ValidarCampos()
        {
            if (cmbVehiculo.SelectedIndex == -1)
            {
                cmbVehiculo.Focus();

                throw new ValidacionException(
                    "Selecciona un vehículo.");
            }

            if (cmbMecanico.SelectedIndex == -1)
            {
                cmbMecanico.Focus();

                throw new ValidacionException(
                    "Selecciona un mecánico.");
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                txtDescripcion.Focus();

                throw new ValidacionException(
                    "El campo Descripción es obligatorio.");
            }

            if (txtDescripcion.Text.Trim().Length > 300)
            {
                throw new ValidacionException(
                    "La descripción no puede superar 300 caracteres.");
            }

            if (dtpFechaIngreso.Value.Date > DateTime.Today)
            {
                dtpFechaIngreso.Focus();

                throw new ValidacionException(
                    "La fecha de ingreso no puede ser futura.");
            }

            if (string.IsNullOrWhiteSpace(txtCosto.Text))
            {
                txtCosto.Focus();

                throw new ValidacionException(
                    "El campo Costo es obligatorio.");
            }

            if (!Validaciones.PrecioValido(txtCosto.Text))
            {
                txtCosto.Focus();

                throw new ValidacionException(
                    "Ingresa un costo válido.\nEjemplo: 850.00");
            }

            if (cmbEstado.SelectedIndex == -1)
            {
                cmbEstado.Focus();

                throw new ValidacionException(
                    "Selecciona un estado.");
            }
        }

        private Reparaciones ObtenerDatos()
        {
            ValidarCampos();

            return new Reparaciones
            {
                IdVehiculo = Convert.ToInt32(
                    cmbVehiculo.SelectedValue),

                IdMecanico = Convert.ToInt32(
                    cmbMecanico.SelectedValue),

                Descripcion = txtDescripcion.Text.Trim(),

                FechaIngreso = dtpFechaIngreso.Value.Date,

                Costo = decimal.Parse(
                    txtCosto.Text,
                    CultureInfo.InvariantCulture),

                Estado = cmbEstado.Text
            };
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Reparaciones nueva = ObtenerDatos();

                repositorio.Guardar(nueva);

                MessageBox.Show(
                    "Reparación guardada correctamente.",
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarReparaciones();
                LimpiarCampos();
            }
            catch (ValidacionException ex)
            {
                MostrarAdvertencia(ex.Message);
            }
            catch (Exception ex)
            {
                MostrarError("Error al guardar: " + ex.Message);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            try
            {
                if (reparacionSeleccionada == null)
                {
                    throw new ValidacionException(
                        "Selecciona una reparación para modificar.");
                }

                Reparaciones actualizada = ObtenerDatos();

                actualizada.IdReparacion =
                    reparacionSeleccionada.IdReparacion;

                repositorio.Actualizar(actualizada);

                MessageBox.Show(
                    "Reparación modificada correctamente.",
                    "Registro actualizado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarReparaciones();
                LimpiarCampos();
            }
            catch (ValidacionException ex)
            {
                MostrarAdvertencia(ex.Message);
            }
            catch (Exception ex)
            {
                MostrarError("Error al modificar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (reparacionSeleccionada == null)
                {
                    throw new ValidacionException(
                        "Selecciona una reparación para eliminar.");
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Deseas eliminar esta reparación?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta != DialogResult.Yes)
                    return;

                repositorio.Eliminar(
                    reparacionSeleccionada.IdReparacion);

                MessageBox.Show(
                    "Reparación eliminada correctamente.",
                    "Registro eliminado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarReparaciones();
                LimpiarCampos();
            }
            catch (ValidacionException ex)
            {
                MostrarAdvertencia(ex.Message);
            }
            catch (Exception ex)
            {
                MostrarError("Error al eliminar: " + ex.Message);
            }
        }

        private void dgvReparaciones_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            reparacionSeleccionada =
                dgvReparaciones.Rows[e.RowIndex].DataBoundItem
                as Reparaciones;

            if (reparacionSeleccionada == null)
                return;

            cmbVehiculo.SelectedValue =
                reparacionSeleccionada.IdVehiculo;

            cmbMecanico.SelectedValue =
                reparacionSeleccionada.IdMecanico;

            txtDescripcion.Text =
                reparacionSeleccionada.Descripcion;

            dtpFechaIngreso.Value =
                reparacionSeleccionada.FechaIngreso;

            txtCosto.Text =
                reparacionSeleccionada.Costo.ToString(
                    "0.00", CultureInfo.InvariantCulture);

            cmbEstado.Text =
                reparacionSeleccionada.Estado;
        }

        private void txtBuscar_TextChanged(
            object sender, EventArgs e)
        {
            string buscar = txtBuscar.Text.Trim().ToLower();

            var resultado = listaReparaciones.Where(r =>
                r.IdReparacion.ToString().Contains(buscar) ||
                r.IdVehiculo.ToString().Contains(buscar) ||
                r.IdMecanico.ToString().Contains(buscar) ||
                (r.Descripcion ?? "").ToLower().Contains(buscar) ||
                (r.Estado ?? "").ToLower().Contains(buscar)
            ).ToList();

            dgvReparaciones.DataSource = null;
            dgvReparaciones.DataSource = resultado;
            dgvReparaciones.ClearSelection();

            reparacionSeleccionada = null;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            cmbVehiculo.SelectedIndex = -1;
            cmbMecanico.SelectedIndex = -1;

            txtDescripcion.Clear();
            txtCosto.Clear();
            txtBuscar.Clear();

            dtpFechaIngreso.Value = DateTime.Today;

            cmbEstado.SelectedIndex = -1;

            reparacionSeleccionada = null;

            dgvReparaciones.ClearSelection();
            cmbVehiculo.Focus();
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