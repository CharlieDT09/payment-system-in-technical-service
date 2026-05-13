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
    public partial class ResultadoForm : Form
    {
        private Servicio servicio;
        public ResultadoForm(Servicio servicio)
        {
            InitializeComponent();
            this.servicio = servicio;
        }

        private void ResultadoForm_Load(object sender, EventArgs e)
        {
            double subtotal = CalculadoraServicio.CalcularSubtotal(servicio.getTipoEquipo(), servicio.getHorasTrabajo());
            double diagnostico = CalculadoraServicio.CalcularDiagnostico(servicio.getTipoFalla(), servicio.getTipoEquipo());
            double itbms = CalculadoraServicio.CalcularITBMS(subtotal, diagnostico);
            double total = CalculadoraServicio.CalcularTotal(subtotal, diagnostico, itbms);

            lbResultado.Text =
                "Cliente: " + servicio.getnombreCliente() + "\n\n" +
                "Equipo: " + servicio.getTipoEquipo() + "\n\n" +
                "Falla: " + servicio.getTipoFalla() + "\n\n" +
                "Subtotal: B/. " + subtotal.ToString("F2") + "\n\n" +
                "Diagnóstico: B/. " + diagnostico.ToString("F2") + "\n\n" +
                "ITBMS (7%): B/. " + itbms.ToString("F2") + "\n\n" +
                "Total a pagar: B/. " + total.ToString("F2");
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
