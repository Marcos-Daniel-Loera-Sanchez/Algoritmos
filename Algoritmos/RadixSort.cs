using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    public static class RadixSort
    {
        public static void Sort(int[] a, SortMetrics m)
        {
            int max = a[0];
            for (int i = 1; i < a.Length; i++)
            {
                m.Comparisons++;
                if (a[i] > max) max = a[i];
            }

            for (int exp = 1; max / exp > 0; exp *= 10)
            {
                CountByDigit(a, exp, m);
            }
        }

        private static void CountByDigit(int[] a, int exp, SortMetrics m)
        {
            int n = a.Length;
            int[] output = new int[n];
            int[] count = new int[10];

            // Contar ocurrencias
            for (int i = 0; i < n; i++)
            {
                m.Steps++;
                count[(a[i] / exp) % 10]++;
            }

            // Acumulado
            for (int i = 1; i < 10; i++)
            {
                m.Steps++;
                count[i] += count[i - 1];
            }

            // Construir salida (estable)
            for (int i = n - 1; i >= 0; i--)
            {
                m.Steps++;
                int digit = (a[i] / exp) % 10;
                output[--count[digit]] = a[i];
            }

            // Copiar al arreglo original
            for (int i = 0; i < n; i++)
            {
                m.Steps++;
                a[i] = output[i];
            }
        }
    }
}
