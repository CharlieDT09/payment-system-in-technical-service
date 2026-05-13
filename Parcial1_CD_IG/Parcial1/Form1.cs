using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Parcial1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btCalcular_Click(object sender, EventArgs e)
        {

            string nombre = tbNombre.Text;
            string equipo = cbTipoDeEquipo.SelectedItem.ToString();
            string falla = cbTipoDeFalla.SelectedItem.ToString();
            double horasTrabajo = Convert.ToDouble(tbHorasTrabajo.Text);

            Servicio servicio = new Servicio(nombre, equipo, falla, horasTrabajo);

            ResultadoForm resultado = new ResultadoForm(servicio);
            resultado.Show();
        }
        private void btSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}
