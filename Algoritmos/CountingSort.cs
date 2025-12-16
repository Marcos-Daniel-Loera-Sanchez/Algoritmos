using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    public static class CountingSort
    {
        public static void Sort(int[] a, SortMetrics m)
        {
            int max = a[0];
            for (int i = 1; i < a.Length; i++)
            {
                m.Comparisons++;
                if (a[i] > max) max = a[i];
            }

            int[] count = new int[max + 1];

            // Contar ocurrencias
            for (int i = 0; i < a.Length; i++)
            {
                m.Steps++;
                count[a[i]]++;
            }

            // Reconstruir arreglo
            int index = 0;
            for (int i = 0; i < count.Length; i++)
            {
                while (count[i]-- > 0)
                {
                    m.Steps++;
                    a[index++] = i;
                }
            }
        }
    }
}

