using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema_2
{
    internal class Problema2
    {
        public string CrearResumenVenta(long productCode, string productDescription, int quantity, decimal unitPrice)
        {

            var product = new
            {
                Code = productCode,
                Description = productDescription,
                Quantity = quantity,
                UnitPrice = unitPrice,
                TotalPrice = quantity <= 0 ? 0 : quantity * unitPrice
            };
            return $"[{product.Code}] {product.Description} - {product.TotalPrice:C}";
        }
    }
}
