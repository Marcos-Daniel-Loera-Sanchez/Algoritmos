using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    public static class CocktailSort
    {
        public static void Sort(int[] a, SortMetrics m)
        {
            bool swapped = true;
            int start = 0;
            int end = a.Length - 1;

            while (swapped)
            {
                swapped = false;

                // Recorrido de izquierda a derecha
                for (int i = start; i < end; i++)
                {
                    m.Steps++;
                    m.Comparisons++;

                    if (a[i] > a[i + 1])
                    {
                        (a[i], a[i + 1]) = (a[i + 1], a[i]);
                        m.Swaps++;
                        swapped = true;
                    }
                }

                if (!swapped) break;

                swapped = false;
                end--;

                // Recorrido de derecha a izquierda
                for (int i = end; i > start; i--)
                {
                    m.Steps++;
                    m.Comparisons++;

                    if (a[i] < a[i - 1])
                    {
                        (a[i], a[i - 1]) = (a[i - 1], a[i]);
                        m.Swaps++;
                        swapped = true;
                    }
                }

                start++;
            }
        }
    }
}
