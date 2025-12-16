using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    public static class SelectionSort
    {
        public static void Sort(int[] a, SortMetrics m)
        {
            for (int i = 0; i < a.Length - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < a.Length; j++)
                {
                    m.Steps++; m.Comparisons++;
                    if (a[j] < a[min]) min = j;
                }
                (a[i], a[min]) = (a[min], a[i]); m.Swaps++;
            }
        }
    }
}
