using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema_5
{
    internal class Problema5
    {
        public decimal ObtenerImporteFinal(Sale sale)
        {
            Console.WriteLine($"Ejecutando cálculo para el tipo: {sale.GetType().Name}");
            return sale.CalculateTotal();
        }
    }
}
