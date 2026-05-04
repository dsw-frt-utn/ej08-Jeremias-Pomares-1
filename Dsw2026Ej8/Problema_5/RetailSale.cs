using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema_5
{
    internal class RetailSale : Sale
    {
        public override decimal CalculateTotal()
        {
            return amount;
        }
    }
}
