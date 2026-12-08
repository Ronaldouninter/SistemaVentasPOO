using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SistemaVentasPOO.Modelos;
using SistemaVentasPOO.Repositorios;
using SistemaVentasPOO.Utilidades;
using SistemaVentasPOO.Excepciones;


namespace SistemaVentasPOO.Formularios
{
    public partial class FrmInventario : Form
    {
        private ProductoRepositorio repositorio = new ProductoRepositorio();

        private Inventario inventario = new Inventario();

        public FrmInventario()
        {
            InitializeComponent();

            dgvInventario.ReadOnly = true;
            dgvInventario.AllowUserToAddRows = false;
            dgvInventario.MultiSelect = false;

            dgvInventario.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvInventario.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            txtBuscar.TextChanged -= txtBuscar_TextChanged;
            txtBuscar.TextChanged += txtBuscar_TextChanged;

            btnBuscarId.Click -= btnBuscarId_Click;
            btnBuscarId.Click += btnBuscarId_Click;

            btnStockBajo.Click -= btnStockBajo_Click;
            btnStockBajo.Click += btnStockBajo_Click;

            btnOrdenarNombre.Click -= btnOrdenarNombre_Click;
            btnOrdenarNombre.Click += btnOrdenarNombre_Click;

            btnOrdenarPrecio.Click -= btnOrdenarPrecio_Click;
            btnOrdenarPrecio.Click += btnOrdenarPrecio_Click;

            btnTodos.Click -= btnTodos_Click;
            btnTodos.Click += btnTodos_Click;

            CargarInventario();
        }

        private void CargarInventario()
        {
            try
            {
                inventario.Cargar(
                    repositorio.ObtenerTodos());

                Mostrar(inventario.ObtenerTodos());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Mostrar(List<Productos> lista)
        {
            dgvInventario.DataSource = null;
            dgvInventario.DataSource = lista;

            dgvInventario.ClearSelection();
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            Mostrar(inventario.BuscarPorNombre(
               txtBuscar.Text.Trim()));
        }

        private void btnBuscarId_Click(object sender, EventArgs e)
        {
            try
            {
                int id;

                if (!int.TryParse(txtId.Text, out id)
                    || id <= 0)
                {
                    throw new DatosInvalidosException(
                        "Escribe un ID válido.");
                }

                Productos producto =
                    inventario.BuscarPorId(id);

                Mostrar(new List<Productos>
                {
                    producto
                });
            }
            catch (DatosInvalidosException ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Datos inválidos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
        

        private void btnOrdenarNombre_Click(object sender, EventArgs e)
        {
            Mostrar(inventario.OrdenarPorNombre());
        }

        private void btnStockBajo_Click(object sender, EventArgs e)
        {
            Mostrar(inventario.ObtenerStockBajo());
        }

        private void btnOrdenarPrecio_Click(object sender, EventArgs e)
        {
            Mostrar(inventario.OrdenarPorPrecio());
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            txtId.Clear();

            CargarInventario();
        }
    }
}
