using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Globalization;
using Microsoft.Data.SqlClient;
using SistemaVentasPOO.Modelos;
using SistemaVentasPOO.Repositorios;
using SistemaVentasPOO.Utilidades;
using SistemaVentasPOO.Excepciones;

namespace SistemaVentasPOO.Formularios
{
    public partial class FrmProductos : Form
    {
        private ProductoRepositorio repositorio =
            new ProductoRepositorio();

        private Productos productoSeleccionado = null;

        private List<Productos> listaProductos =
            new List<Productos>();

        public FrmProductos()
        {
            InitializeComponent();

            txtPrecio.KeyPress += Validaciones.SoloDecimales;
            nudStock.KeyPress += Validaciones.SoloNumeros;

            txtNombre.MaxLength = 100;
            txtDescripcion.MaxLength = 200;

            this.Text = "Registro de productos";

            dgvProductos.ReadOnly = true;
            dgvProductos.MultiSelect = false;
            dgvProductos.AllowUserToAddRows = false;

            dgvProductos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProductos.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            cmbCategoria.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cmbCategoria.Items.Clear();

            cmbCategoria.Items.AddRange(new object[]
            {
                "Lubricantes",
                "Filtros",
                "Frenos",
                "Motor",
                "Electricidad",
                "Suspensión",
                "Transmisión",
                "Herramientas",
                "Otros"
            });

            cmbCategoria.SelectedIndex = -1;

            nudStock.Minimum = 0;
            nudStock.Maximum = int.MaxValue;
            nudStock.DecimalPlaces = 0;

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

            dgvProductos.CellContentClick -=
                dgvProductos_CellContentClick;

            dgvProductos.CellClick -=
                dgvProductos_CellContentClick;

            dgvProductos.CellClick +=
                dgvProductos_CellContentClick;

            CargarProductos();
        }

        private void CargarProductos()
        {
            try
            {
                listaProductos = repositorio.ObtenerTodos();

                dgvProductos.DataSource = null;
                dgvProductos.DataSource = listaProductos;
                dgvProductos.ClearSelection();

                productoSeleccionado = null;
            }
            catch (Exception ex)
            {
                MostrarError("Error al cargar: " + ex.Message);
            }
        }

        private void ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                txtNombre.Focus();

                throw new ValidacionException(
                    "El campo Nombre es obligatorio.");
            }

            if (string.IsNullOrWhiteSpace(txtDescripcion.Text))
            {
                txtDescripcion.Focus();

                throw new ValidacionException(
                    "El campo Descripción es obligatorio.");
            }

            if (txtNombre.Text.Trim().Length > 100 ||
                txtDescripcion.Text.Trim().Length > 200)
            {
                throw new ValidacionException(
                    "El nombre o la descripción son demasiado largos.");
            }

            if (cmbCategoria.SelectedIndex == -1)
            {
                cmbCategoria.Focus();

                throw new ValidacionException(
                    "Selecciona una categoría.");
            }

            if (string.IsNullOrWhiteSpace(txtPrecio.Text))
            {
                txtPrecio.Focus();

                throw new ValidacionException(
                    "El campo Precio es obligatorio.");
            }

            if (!Validaciones.PrecioValido(txtPrecio.Text))
            {
                txtPrecio.Focus();

                throw new ValidacionException(
                    "Ingresa un precio válido.\nEjemplo: 150.50");
            }

            if (string.IsNullOrWhiteSpace(nudStock.Text))
            {
                nudStock.Focus();

                throw new ValidacionException(
                    "El campo Stock es obligatorio.");
            }

            if (!Validaciones.StockValido(nudStock.Text))
            {
                nudStock.Focus();

                throw new ValidacionException(
                    "El stock debe ser un número entero no negativo.\nEjemplo: 25");
            }
        }

        private Productos ObtenerDatos()
        {
            ValidarCampos();

            return new Productos
            {
                Nombre = txtNombre.Text.Trim(),
                Descripcion = txtDescripcion.Text.Trim(),
                Categoria = cmbCategoria.Text,

                Precio = decimal.Parse(
                    txtPrecio.Text,
                    CultureInfo.InvariantCulture),

                Stock = Convert.ToInt32(nudStock.Value)
            };
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                Productos nuevo = ObtenerDatos();

                repositorio.Guardar(nuevo);

                MessageBox.Show(
                    "Producto guardado correctamente.",
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarProductos();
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
                if (productoSeleccionado == null)
                {
                    throw new ValidacionException(
                        "Selecciona un producto para modificar.");
                }

                Productos actualizado = ObtenerDatos();

                actualizado.IdProducto =
                    productoSeleccionado.IdProducto;

                repositorio.Actualizar(actualizado);

                MessageBox.Show(
                    "Producto modificado correctamente.",
                    "Registro actualizado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarProductos();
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
                if (productoSeleccionado == null)
                {
                    throw new ValidacionException(
                        "Selecciona un producto para eliminar.");
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Deseas eliminar este producto?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta != DialogResult.Yes)
                    return;

                repositorio.Eliminar(
                    productoSeleccionado.IdProducto);

                MessageBox.Show(
                    "Producto eliminado correctamente.",
                    "Registro eliminado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarProductos();
                LimpiarCampos();
            }
            catch (ValidacionException ex)
            {
                MostrarAdvertencia(ex.Message);
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MostrarAdvertencia(
                    "No puedes eliminar este producto porque tiene ventas registradas.");
            }
            catch (Exception ex)
            {
                MostrarError("Error al eliminar: " + ex.Message);
            }
        }

        private void dgvProductos_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            productoSeleccionado =
                dgvProductos.Rows[e.RowIndex].DataBoundItem
                as Productos;

            if (productoSeleccionado == null)
                return;

            txtNombre.Text = productoSeleccionado.Nombre;

            txtDescripcion.Text =
                productoSeleccionado.Descripcion;

            if (!cmbCategoria.Items.Contains(
                productoSeleccionado.Categoria))
            {
                cmbCategoria.Items.Add(
                    productoSeleccionado.Categoria);
            }

            cmbCategoria.SelectedItem =
                productoSeleccionado.Categoria;

            txtPrecio.Text =
                productoSeleccionado.Precio.ToString(
                    "0.00", CultureInfo.InvariantCulture);

            nudStock.Value = productoSeleccionado.Stock;
        }

        private void txtBuscar_TextChanged(
            object sender, EventArgs e)
        {
            string buscar = txtBuscar.Text.Trim().ToLower();

            var resultado = listaProductos.Where(p =>
                p.IdProducto.ToString().Contains(buscar) ||
                (p.Nombre ?? "").ToLower().Contains(buscar) ||
                (p.Descripcion ?? "").ToLower().Contains(buscar) ||
                (p.Categoria ?? "").ToLower().Contains(buscar)
            ).ToList();

            dgvProductos.DataSource = null;
            dgvProductos.DataSource = resultado;
            dgvProductos.ClearSelection();

            productoSeleccionado = null;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtPrecio.Clear();
            txtBuscar.Clear();

            cmbCategoria.SelectedIndex = -1;

            nudStock.Value = 0;

            productoSeleccionado = null;

            dgvProductos.ClearSelection();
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