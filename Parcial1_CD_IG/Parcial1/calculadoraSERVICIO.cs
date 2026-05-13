using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Parcial1
{
    internal class CalculadoraServicio
    {
        public static bool ValidarCampos(string tipoEquipo, string tipoFalla, string Nombre, string horasTrabajo)
        {
            if (tipoEquipo == "" || tipoFalla == "" || Nombre == "" || horasTrabajo == "")
            {
                return false;
            }
            else
            {
                return true;
            }
        }
        public static double CalcularTarifaHora(string tipoEquipo)
        {
            double tarifa = 0;
            if (tipoEquipo == "Laptop")
                tarifa = 15.00;

            else if (tipoEquipo == "Desktop")
                tarifa = 12.00;

            else if (tipoEquipo == "Celular")
                tarifa = 18.00;

            return tarifa;
        }

        public static double CalcularSubtotal(string tipoEquipo, double horasTrabajo)
        {
            return CalcularTarifaHora(tipoEquipo) * horasTrabajo;
        }

        public static double CalcularDiagnostico(string tipoFalla, string  tipoEquipo)
        {
            double diagnostico = 0;
            
            if (tipoFalla == "Hardware" ||  tipoFalla == "Software")
            {
                diagnostico = 10.00;
            }

            else if (tipoFalla == "Ambas")
            {
                if (tipoEquipo == "Celular" || tipoEquipo == "Laptop")
                    diagnostico = 30.00;


                else
                    diagnostico = 20.00;
            }
            
            return diagnostico;
        }

        public static double CalcularITBMS(double subtotal, double diagnostico)
        {
            return (subtotal + diagnostico) * 0.07;
        }

        public static double CalcularTotal(double subtotal, double diagnostico, double itbms)
        {
            return subtotal + diagnostico + itbms;
        }
    }
}
