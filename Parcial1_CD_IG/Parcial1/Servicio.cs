using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parcial1
{
    public class Servicio
    {
        private string nombreCliente;
        private string tipoEquipo;
        private string tipoFalla;
        private double horasTrabajo;

        public Servicio(string nombreCliente, string tipoEquipo, string tipoFalla, double horasTrabajo)
        {
            this.nombreCliente = nombreCliente;
            this.tipoEquipo = tipoEquipo;
            this.tipoFalla = tipoFalla;
            this.horasTrabajo = horasTrabajo;
        }
        public string getnombreCliente()
        {
            return nombreCliente;
        }

        public string getTipoEquipo()
        {  
            return tipoEquipo;
        }

        public string getTipoFalla()
        {
            return tipoFalla;
        }

        public double getHorasTrabajo()
        {
            return horasTrabajo;
        }

    }
}
