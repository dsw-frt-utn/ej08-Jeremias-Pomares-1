using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema_3
{
    internal class Problema3
    {
        public string CompararCopias(int originalValue, Product product)
        {
            int copyValue = originalValue;

            copyValue++;
            
            Product copyProduct = product;

            copyProduct.SetDescription("Copia del producto");

            return $"{originalValue}, {copyValue}, {product.GetDescription()}";

        }
    }
}
