using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using SistemaVentasPOO.Modelos;
using SistemaVentasPOO.Repositorios;
using SistemaVentasPOO.Utilidades;
using SistemaVentasPOO.Excepciones;

namespace SistemaVentasPOO.Formularios
{
    public partial class FrmVentas : Form
    {
        private ClienteRepositorio clienteRepositorio =
            new ClienteRepositorio();

        private ProductoRepositorio productoRepositorio =
            new ProductoRepositorio();

        private VentaRepositorio ventaRepositorio =
            new VentaRepositorio();

        private List<DetalleVenta> detalles =
            new List<DetalleVenta>();

        public FrmVentas()
        {
            InitializeComponent();

            this.Text = "Registro de ventas";

            cmbCliente.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbProducto.DropDownStyle =
                ComboBoxStyle.DropDownList;

            txtPrecio.ReadOnly = true;
            txtStock.ReadOnly = true;
            txtTotal.ReadOnly = true;

            nudCantidad.Minimum = 1;
            nudCantidad.Maximum = int.MaxValue;
            nudCantidad.DecimalPlaces = 0;
            nudCantidad.Value = 1;

            nudCantidad.KeyPress += Validaciones.SoloNumeros;

            dgvDetalleVenta.ReadOnly = true;
            dgvDetalleVenta.MultiSelect = false;
            dgvDetalleVenta.AllowUserToAddRows = false;

            dgvDetalleVenta.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvDetalleVenta.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            cmbProducto.SelectedIndexChanged -=
                cmbProducto_SelectedIndexChanged;

            cmbProducto.SelectedIndexChanged +=
                cmbProducto_SelectedIndexChanged;

            btnAgregar.Click -= btnAgregar_Click;
            btnAgregar.Click += btnAgregar_Click;

            btnQuitar.Click -= btnQuitar_Click;
            btnQuitar.Click += btnQuitar_Click;

            btnGuardar.Click -= btnGuardar_Click;
            btnGuardar.Click += btnGuardar_Click;

            btnLimpiar.Click -= btnLimpiar_Click;
            btnLimpiar.Click += btnLimpiar_Click;

            CargarClientes();
            CargarProductos();
            ActualizarTabla();
        }

        private void CargarClientes()
        {
            try
            {
                cmbCliente.DisplayMember = "Nombre";
                cmbCliente.ValueMember = "IdCliente";

                cmbCliente.DataSource =
                    clienteRepositorio.ObtenerTodos();

                cmbCliente.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MostrarError(
                    "Error al cargar clientes: " + ex.Message);
            }
        }

        private void CargarProductos()
        {
            try
            {
                cmbProducto.DisplayMember = "Nombre";
                cmbProducto.ValueMember = "IdProducto";

                cmbProducto.DataSource =
                    productoRepositorio.ObtenerTodos();

                cmbProducto.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MostrarError(
                    "Error al cargar productos: " + ex.Message);
            }
        }

        private void cmbProducto_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            Productos producto =
                cmbProducto.SelectedItem as Productos;

            if (producto == null)
            {
                txtPrecio.Clear();
                txtStock.Clear();
                return;
            }

            int cantidadAgregada = detalles
                .Where(d => d.IdProducto == producto.IdProducto)
                .Sum(d => d.Cantidad);

            int disponible = producto.Stock - cantidadAgregada;

            txtPrecio.Text = producto.Precio.ToString("0.00");

            txtStock.Text = disponible.ToString();

            nudCantidad.Value = 1;
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            try
            {
                Productos producto =
                    cmbProducto.SelectedItem as Productos;

                if (producto == null)
                {
                    cmbProducto.Focus();

                    throw new ValidacionException(
                        "Selecciona un producto.");
                }

                if (string.IsNullOrWhiteSpace(nudCantidad.Text))
                {
                    nudCantidad.Focus();

                    throw new ValidacionException(
                        "El campo Cantidad es obligatorio.");
                }

                if (!Validaciones.CantidadValida(nudCantidad.Text))
                {
                    nudCantidad.Focus();

                    throw new ValidacionException(
                        "La cantidad debe ser un número entero mayor a cero.");
                }

                int cantidad =
                    Convert.ToInt32(nudCantidad.Value);

                DetalleVenta existente = detalles.FirstOrDefault(
                    d => d.IdProducto == producto.IdProducto);

                int cantidadAnterior =
                    existente == null ? 0 : existente.Cantidad;

                int disponible =
                    producto.Stock - cantidadAnterior;

                if (disponible <= 0)
                {
                    throw new ValidacionException(
                        "Este producto no tiene stock disponible.");
                }

                if (cantidad > disponible)
                {
                    nudCantidad.Focus();

                    throw new ValidacionException(
                        "No hay suficiente stock.\nCantidad disponible: "
                        + disponible);
                }

                if (existente != null)
                {
                    existente.Cantidad += cantidad;
                }
                else
                {
                    detalles.Add(new DetalleVenta
                    {
                        IdProducto = producto.IdProducto,
                        NombreProducto = producto.Nombre,
                        Cantidad = cantidad,
                        PrecioUnitario = producto.Precio
                    });
                }

                ActualizarTabla();

                cmbProducto_SelectedIndexChanged(
                    sender, EventArgs.Empty);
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

        private void ActualizarTabla()
        {
            dgvDetalleVenta.DataSource = null;
            dgvDetalleVenta.DataSource = detalles.ToList();

            if (dgvDetalleVenta.Columns["IdDetalle"] != null)
                dgvDetalleVenta.Columns["IdDetalle"].Visible = false;

            if (dgvDetalleVenta.Columns["IdVenta"] != null)
                dgvDetalleVenta.Columns["IdVenta"].Visible = false;

            if (dgvDetalleVenta.Columns["IdProducto"] != null)
                dgvDetalleVenta.Columns["IdProducto"].Visible = false;

            if (dgvDetalleVenta.Columns["NombreProducto"] != null)
                dgvDetalleVenta.Columns["NombreProducto"].HeaderText =
                    "Producto";

            if (dgvDetalleVenta.Columns["PrecioUnitario"] != null)
                dgvDetalleVenta.Columns["PrecioUnitario"]
                    .DefaultCellStyle.Format = "C2";

            if (dgvDetalleVenta.Columns["Subtotal"] != null)
                dgvDetalleVenta.Columns["Subtotal"]
                    .DefaultCellStyle.Format = "C2";

            decimal total = detalles.Sum(d => d.Subtotal);

            txtTotal.Text = total.ToString("C2");

            dgvDetalleVenta.ClearSelection();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvDetalleVenta.SelectedRows.Count == 0)
                {
                    throw new ValidacionException(
                        "Selecciona un producto de la tabla.");
                }

                DetalleVenta detalle =
                    dgvDetalleVenta.SelectedRows[0].DataBoundItem
                    as DetalleVenta;

                if (detalle == null)
                {
                    throw new ValidacionException(
                        "No se encontró el producto seleccionado.");
                }

                detalles.Remove(detalle);

                ActualizarTabla();

                cmbProducto_SelectedIndexChanged(
                    sender, EventArgs.Empty);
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

        private void ValidarVenta()
        {
            if (cmbCliente.SelectedIndex == -1)
            {
                cmbCliente.Focus();

                throw new ValidacionException(
                    "Selecciona un cliente.");
            }

            if (detalles.Count == 0)
            {
                cmbProducto.Focus();

                throw new ValidacionException(
                    "Agrega al menos un producto a la venta.");
            }

            if (dtpFecha.Value.Date > DateTime.Today)
            {
                dtpFecha.Focus();

                throw new ValidacionException(
                    "La fecha de venta no puede ser futura.");
            }

            var productosActuales =
                productoRepositorio.ObtenerTodos();

            foreach (DetalleVenta detalle in detalles)
            {
                Productos producto =
                    productosActuales.FirstOrDefault(
                        p => p.IdProducto == detalle.IdProducto);

                if (producto == null)
                {
                    throw new ValidacionException(
                        "Un producto de la venta ya no está disponible.");
                }

                if (detalle.Cantidad <= 0)
                {
                    throw new ValidacionException(
                        "La cantidad debe ser mayor a cero.");
                }

                if (detalle.Cantidad > producto.Stock)
                {
                    throw new ValidacionException(
                        "Stock insuficiente para: " +
                        producto.Nombre +
                        "\nDisponible: " + producto.Stock);
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                ValidarVenta();

                DialogResult respuesta = MessageBox.Show(
                    "¿Deseas registrar esta venta?",
                    "Confirmar venta",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta != DialogResult.Yes)
                    return;

                Ventas venta = new Ventas
                {
                    IdCliente = Convert.ToInt32(
                        cmbCliente.SelectedValue),

                    Fecha = dtpFecha.Value,

                    Detalles = detalles.ToList()
                };

                int idVenta = ventaRepositorio.Guardar(venta);

                MessageBox.Show(
                    "Venta registrada correctamente.\n" +
                    "Folio: " + idVenta + "\n" +
                    "Total: " + venta.Total.ToString("C2"),
                    "Venta exitosa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarVenta();
                CargarProductos();
            }
            catch (ValidacionException ex)
            {
                MostrarAdvertencia(ex.Message);
            }
            catch (Exception ex)
            {
                MostrarError(
                    "Error al guardar la venta: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarVenta();
            CargarProductos();
        }

        private void LimpiarVenta()
        {
            detalles.Clear();

            cmbCliente.SelectedIndex = -1;
            cmbProducto.SelectedIndex = -1;

            txtPrecio.Clear();
            txtStock.Clear();

            nudCantidad.Value = 1;

            dtpFecha.Value = DateTime.Now;

            ActualizarTabla();

            cmbCliente.Focus();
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