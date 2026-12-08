using System;
using System.Windows.Forms;
using SistemaVentasPOO.Repositorios;
using SistemaVentasPOO.Utilidades;

namespace SistemaVentasPOO.Formularios
{
    public partial class FrmHistorialVentas : Form
    {
        private HistorialVentaRepositorio repositorio =
            new HistorialVentaRepositorio();

        private int idVentaSeleccionada = 0;

        public FrmHistorialVentas()
        {
            InitializeComponent();

            dgvVentas.ReadOnly = true;
            dgvDetalles.ReadOnly = true;

            dgvVentas.AllowUserToAddRows = false;
            dgvDetalles.AllowUserToAddRows = false;

            dgvVentas.MultiSelect = false;

            dgvVentas.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvVentas.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvDetalles.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            btnCancelar.Enabled = false;

            txtBuscar.TextChanged -= txtBuscar_TextChanged;
            txtBuscar.TextChanged += txtBuscar_TextChanged;

            dgvVentas.CellClick -= dgvVentas_CellClick;
            dgvVentas.CellClick += dgvVentas_CellClick;

            btnActualizar.Click -= btnActualizar_Click;
            btnActualizar.Click += btnActualizar_Click;

            btnCancelar.Click -= btnCancelar_Click;
            btnCancelar.Click += btnCancelar_Click;

            btnCerrar.Click -= btnCerrar_Click;
            btnCerrar.Click += btnCerrar_Click;

            CargarVentas();
        }

        private void CargarVentas()
        {
            idVentaSeleccionada = 0;

            btnCancelar.Enabled = false;

            dgvDetalles.DataSource = null;

            try
            {
                dgvVentas.DataSource =
                    repositorio.ObtenerVentas(
                        txtBuscar.Text.Trim());

                dgvVentas.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void txtBuscar_TextChanged(
            object sender, EventArgs e)
        {
            CargarVentas();
        }

        private void dgvVentas_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            idVentaSeleccionada = 0;
            btnCancelar.Enabled = false;

            try
            {
                DataGridViewRow fila =
                    dgvVentas.Rows[e.RowIndex];

                idVentaSeleccionada =
                    Convert.ToInt32(
                        fila.Cells["IdVenta"].Value);

                string estado = Convert.ToString(
                    fila.Cells["Estado"].Value);

                dgvDetalles.DataSource =
                    repositorio.ObtenerDetalles(
                        idVentaSeleccionada);

                btnCancelar.Enabled =
                    estado == "Realizada" &&
                    Sesion.EsAdministrador;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnActualizar_Click(
            object sender, EventArgs e)
        {
            CargarVentas();
        }

        private void btnCancelar_Click(
            object sender, EventArgs e)
        {
            if (!Sesion.EsAdministrador)
                return;

            if (idVentaSeleccionada == 0)
            {
                MessageBox.Show(
                    "Selecciona una venta.");

                return;
            }

            DialogResult respuesta =
                MessageBox.Show(
                    "¿Deseas cancelar esta venta? " +
                    "Los productos regresarán al inventario.",
                    "Confirmar cancelación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (respuesta != DialogResult.Yes)
                return;

            try
            {
                repositorio.CancelarVenta(
                    idVentaSeleccionada);

                MessageBox.Show(
                    "Venta cancelada correctamente.");

                CargarVentas();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnCerrar_Click(
            object sender, EventArgs e)
        {
            this.Close();
        }
    }
}