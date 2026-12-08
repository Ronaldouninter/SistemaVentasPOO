using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaVentasPOO.Modelos;
using SistemaVentasPOO.Repositorios;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SistemaVentasPOO.Formularios
{
    public partial class FrmResumen : Form
    {
        private ResumenRepositorio repositorio = new ResumenRepositorio();

        private SemaphoreSlim semaforo = new SemaphoreSlim(1, 1);
        public FrmResumen()
        {
            InitializeComponent();

            progressBar1.Visible = false;

            progressBar1.Style =
                ProgressBarStyle.Marquee;

            btnActualizar.Click -= btnActualizar_Click;
            btnActualizar.Click += btnActualizar_Click;

            btnCerrar.Click -= btnCerrar_Click;
            btnCerrar.Click += btnCerrar_Click;

            this.Shown -= FrmResumen_Shown;
            this.Shown += FrmResumen_Shown;
        }
        private async void FrmResumen_Shown(
           object sender, EventArgs e)
        {
            await CargarDatosAsync();
        }

        private async void btnActualizar_Click(
            object sender, EventArgs e)
        {
            await CargarDatosAsync();
        }

        private async Task CargarDatosAsync()
        {
            if (!await semaforo.WaitAsync(0))
                return;

            try
            {
                btnActualizar.Enabled = false;

                progressBar1.Visible = true;

                lblEstado.Text = "Cargando información...";

                ResumenTaller resumen =
                    await repositorio.ObtenerResumenAsync();

                if (IsDisposed || Disposing)
                    return;

                lblClientes.Text =
                    "Clientes: " + resumen.TotalClientes;

                lblVehiculos.Text =
                    "Vehículos: " + resumen.TotalVehiculos;

                lblMecanicos.Text =
                    "Mecánicos: " + resumen.TotalMecanicos;

                lblProductos.Text =
                    "Productos: " + resumen.TotalProductos;

                lblReparaciones.Text =
                    "Reparaciones pendientes: " +
                    resumen.ReparacionesPendientes;

                lblVentas.Text =
                    "Ventas: " + resumen.TotalVentas;

                lblIngresos.Text =
                    "Ingresos: $" +
                    resumen.IngresosTotales.ToString("N2");

                lblStockBajo.Text =
                    "Stock bajo: " +
                    resumen.ProductosStockBajo;

                lblEstado.Text =
                    "Actualizado: " +
                    DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                if (!IsDisposed && !Disposing)
                {
                    lblEstado.Text = "Error al cargar datos";

                    MessageBox.Show(
                        ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                if (!IsDisposed && !Disposing)
                {
                    progressBar1.Visible = false;
                    btnActualizar.Enabled = true;
                }

                semaforo.Release();
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void FrmResumen_Load(object sender, EventArgs e)
        {

        }
    }
}
