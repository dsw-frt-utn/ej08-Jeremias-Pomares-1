using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema_5
{
    internal class WholesaleSale : Sale
    {
        public override decimal CalculateTotal()
        {
            return amount * 0.1m;
        }
    }
}
