using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaVentasPOO.Modelos;
using SistemaVentasPOO.Repositorios;
using SistemaVentasPOO.Utilidades;
using SistemaVentasPOO.Excepciones;

namespace SistemaVentasPOO.Formularios
{
    public partial class FrmMecanicos : Form
    {
        private MecanicoRepositorio repositorio =
            new MecanicoRepositorio();

        private Mecanicos mecanicoSeleccionado = null;

        private List<Mecanicos> listaMecanicos =
            new List<Mecanicos>();

        public FrmMecanicos()
        {
            InitializeComponent();

            txtNombre.KeyPress += Validaciones.SoloLetras;

            txtTelefono.KeyPress += Validaciones.SoloNumeros;
            txtTelefono.MaxLength = 10;

            txtCorreo.KeyPress += Validaciones.SoloCorreo;
            txtCorreo.MaxLength = 100;

            this.Text = "Registro de mecánicos";

            dgvMecanicos.ReadOnly = true;

            dgvMecanicos.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvMecanicos.MultiSelect = false;
            dgvMecanicos.AllowUserToAddRows = false;

            dgvMecanicos.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvMecanicos.CellClick -=
                dgvMecanicos_CellContentClick;

            dgvMecanicos.CellClick +=
                dgvMecanicos_CellContentClick;

            CargarMecanicos();
        }

        private void CargarMecanicos()
        {
            try
            {
                listaMecanicos = repositorio.ObtenerTodos();

                dgvMecanicos.DataSource = null;
                dgvMecanicos.DataSource = listaMecanicos;

                dgvMecanicos.ClearSelection();

                mecanicoSeleccionado = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al cargar: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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

            if (string.IsNullOrWhiteSpace(txtEspecialidad.Text))
            {
                txtEspecialidad.Focus();

                throw new ValidacionException(
                    "El campo Especialidad es obligatorio.\nEjemplo: Mecánica general");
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
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            try
            {
                ValidarCampos();

                Mecanicos nuevo = new Mecanicos
                {
                    Nombre = txtNombre.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Especialidad = txtEspecialidad.Text.Trim(),
                    Correo = txtCorreo.Text.Trim()
                };

                repositorio.Guardar(nuevo);

                MessageBox.Show(
                    "Mecánico guardado correctamente.",
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarMecanicos();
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
                if (mecanicoSeleccionado == null)
                {
                    throw new ValidacionException(
                        "Selecciona un mecánico para modificar.");
                }

                ValidarCampos();

                Mecanicos actualizado = new Mecanicos
                {
                    IdMecanico = mecanicoSeleccionado.IdMecanico,
                    Nombre = txtNombre.Text.Trim(),
                    Telefono = txtTelefono.Text.Trim(),
                    Especialidad = txtEspecialidad.Text.Trim(),
                    Correo = txtCorreo.Text.Trim()
                };

                repositorio.Actualizar(actualizado);

                MessageBox.Show(
                    "Mecánico modificado correctamente.",
                    "Registro actualizado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarMecanicos();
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
                if (mecanicoSeleccionado == null)
                {
                    throw new ValidacionException(
                        "Selecciona un mecánico para eliminar.");
                }

                DialogResult respuesta = MessageBox.Show(
                    "¿Deseas eliminar este mecánico?",
                    "Confirmar eliminación",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (respuesta != DialogResult.Yes)
                    return;

                repositorio.Eliminar(
                    mecanicoSeleccionado.IdMecanico);

                MessageBox.Show(
                    "Mecánico eliminado correctamente.",
                    "Registro eliminado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                CargarMecanicos();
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
                    "No puedes eliminar este mecánico porque tiene reparaciones registradas.",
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

        private void dgvMecanicos_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            mecanicoSeleccionado =
                dgvMecanicos.Rows[e.RowIndex].DataBoundItem
                as Mecanicos;

            if (mecanicoSeleccionado == null)
                return;

            txtNombre.Text = mecanicoSeleccionado.Nombre;
            txtTelefono.Text = mecanicoSeleccionado.Telefono;
            txtEspecialidad.Text = mecanicoSeleccionado.Especialidad;
            txtCorreo.Text = mecanicoSeleccionado.Correo;
        }

        private void txtBuscar_TextChanged(
            object sender, EventArgs e)
        {
            string buscar = txtBuscar.Text.Trim().ToLower();

            var resultado = listaMecanicos.Where(m =>
                (m.Nombre ?? "").ToLower().Contains(buscar) ||
                (m.Telefono ?? "").Contains(buscar) ||
                (m.Especialidad ?? "").ToLower().Contains(buscar) ||
                (m.Correo ?? "").ToLower().Contains(buscar)
            ).ToList();

            dgvMecanicos.DataSource = null;
            dgvMecanicos.DataSource = resultado;
            dgvMecanicos.ClearSelection();

            mecanicoSeleccionado = null;
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            txtNombre.Clear();
            txtTelefono.Clear();
            txtEspecialidad.Clear();
            txtCorreo.Clear();
            txtBuscar.Clear();

            mecanicoSeleccionado = null;

            dgvMecanicos.ClearSelection();
            txtNombre.Focus();
        }

        private void dgvMecanicos_AllowUserToAddRowsChanged(
            object sender, EventArgs e)
        {

        }
    }
}