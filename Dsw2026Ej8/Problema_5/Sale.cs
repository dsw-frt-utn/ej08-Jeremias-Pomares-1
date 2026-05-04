using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema_5
{
    internal class Sale
    {
        protected decimal amount;

        virtual public decimal CalculateTotal()
        {
            return amount;
        }

    }
}
