using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SistemaVentasPOO.Repositorios;
using SistemaVentasPOO.Utilidades;

namespace SistemaVentasPOO.Formularios
{
    public partial class FrmReportes : Form
    {
        private ReporteRepositorio repositorio = new ReporteRepositorio();

        private DataTable reporteActual;

        private string tituloActual;
        private string periodoActual;
        public FrmReportes()
        {
            InitializeComponent();

            cmbTipoReporte.Items.Clear();

            cmbTipoReporte.Items.Add("Ventas");
            cmbTipoReporte.Items.Add("Reparaciones");
            cmbTipoReporte.Items.Add("Inventario");
            cmbTipoReporte.Items.Add("Clientes");

            cmbTipoReporte.SelectedIndex = 0;

            dtpInicio.Value = new DateTime(
                DateTime.Today.Year,
                DateTime.Today.Month, 1);

            dtpFin.Value = DateTime.Today;

            dgvReportes.ReadOnly = true;
            dgvReportes.AllowUserToAddRows = false;

            dgvReportes.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            btnExportar.Enabled = false;

            btnGenerar.Click -= btnGenerar_Click;
            btnGenerar.Click += btnGenerar_Click;

            btnExportar.Click -= btnExportar_Click;
            btnExportar.Click += btnExportar_Click;

            btnCerrar.Click -= btnCerrar_Click;
            btnCerrar.Click += btnCerrar_Click;

            cmbTipoReporte.SelectedIndexChanged -=
                cmbTipoReporte_SelectedIndexChanged;

            cmbTipoReporte.SelectedIndexChanged +=
                cmbTipoReporte_SelectedIndexChanged;

            dtpInicio.ValueChanged += Fechas_ValueChanged;
            dtpFin.ValueChanged += Fechas_ValueChanged;
        }

        private void cmbTipoReporte_SelectedIndexChanged(object sender, EventArgs e)
        {
            string tipo = cmbTipoReporte.Text;

            bool usarFechas =
                tipo == "Ventas" ||
                tipo == "Reparaciones";

            dtpInicio.Enabled = usarFechas;
            dtpFin.Enabled = usarFechas;

            LimpiarReporte();
        }
        private void Fechas_ValueChanged(
           object sender, EventArgs e)
        {
            LimpiarReporte();
        }
        private void LimpiarReporte()
        {
            reporteActual = null;

            dgvReportes.DataSource = null;

            lblTotal.Text = "Total de registros: 0";

            btnExportar.Enabled = false;
        }


        private void dtpInicio_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            LimpiarReporte();

            string tipo = cmbTipoReporte.Text;

            bool usarFechas =
                tipo == "Ventas" ||
                tipo == "Reparaciones";

            if (usarFechas &&
                dtpInicio.Value.Date > dtpFin.Value.Date)
            {
                MessageBox.Show(
                    "La fecha inicial no puede ser mayor a la final.");

                return;
            }

            try
            {
                reporteActual = repositorio.ObtenerReporte(
                    tipo,
                    dtpInicio.Value,
                    dtpFin.Value);

                tituloActual = "Reporte de " + tipo;

                periodoActual = usarFechas
                    ? dtpInicio.Value.ToString("dd/MM/yyyy") +
                      " al " +
                      dtpFin.Value.ToString("dd/MM/yyyy")
                    : "Todos los registros";

                dgvReportes.DataSource = reporteActual;

                lblTotal.Text = "Total de registros: " +
                    reporteActual.Rows.Count;

                btnExportar.Enabled =
                    reporteActual.Rows.Count > 0;

                if (reporteActual.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "No se encontraron registros.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            if (reporteActual == null ||
                reporteActual.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Primero genera un reporte.");

                return;
            }

            using (SaveFileDialog guardar =
                new SaveFileDialog())
            {
                guardar.Filter =
                    "Archivo HTML (*.html)|*.html";

                guardar.FileName =
                    tituloActual.Replace(" ", "_") +
                    "_" +
                    DateTime.Now.ToString("yyyyMMdd_HHmm");

                guardar.DefaultExt = "html";
                guardar.AddExtension = true;

                if (guardar.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        GeneradorReportes.ExportarHTML(
                            reporteActual,
                            tituloActual,
                            periodoActual,
                            guardar.FileName);

                        MessageBox.Show(
                            "Reporte exportado correctamente.");

                        Process.Start(new ProcessStartInfo
                        {
                            FileName = guardar.FileName,
                            UseShellExecute = true
                        });
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Error: " + ex.Message);
                    }
                }
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
