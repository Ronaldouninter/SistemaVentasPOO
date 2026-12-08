using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SistemaVentasPOO.Modelos;
using SistemaVentasPOO.Repositorios;

namespace SistemaVentasPOO.Formularios
{
    public partial class FrmPersonal : Form
    {
        private ClienteRepositorio clienteRepositorio = new ClienteRepositorio();

        private MecanicoRepositorio mecanicoRepositorio = new MecanicoRepositorio();

        private List<Persona> personas = new List<Persona>();

        public FrmPersonal()
        {
            InitializeComponent();
            btnCargar.Click -= btnCargar_Click;
            btnCargar.Click += btnCargar_Click;

            btnCerrar.Click -= btnCerrar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            try
            {
                personas.Clear();
                lstPersonas.Items.Clear();

                foreach (Cliente cliente in
                    clienteRepositorio.ObtenerTodos())
                {
                    personas.Add(cliente);
                }

                foreach (Mecanicos mecanico in
                    mecanicoRepositorio.ObtenerTodos())
                {
                    personas.Add(mecanico);
                }

                foreach (Persona persona in personas)
                {
                    lstPersonas.Items.Add(
                        persona.ObtenerInformacion());
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
