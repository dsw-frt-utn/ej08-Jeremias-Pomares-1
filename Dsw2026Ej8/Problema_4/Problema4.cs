using System;
using System.Collections.Generic;
using System.Text;

namespace Dsw2026Ej8.Problema_4
{
    internal class Problema4
    {
        public double CalcularPromedio(int? nota1, int? nota2, int? nota3)
        {
            int sum = 0;
            int count = 0;
            int?[] notas = { nota1, nota2, nota3 };

            foreach (var nota in notas)
            {
                if (nota.HasValue && nota.Value >= 0 && nota.Value <= 10)
                {
                    sum += nota.Value;
                    count++;
                }
            }

            return count > 0 ? (double)sum / count : 0.0;
        }
    }
}
