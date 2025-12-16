using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    public static class BubbleSort
    {
        public static void Sort(int[] a, SortMetrics m)
        {
            for (int i = 0; i < a.Length - 1; i++)
                for (int j = 0; j < a.Length - i - 1; j++)
                {
                    m.Steps++; m.Comparisons++;
                    if (a[j] > a[j + 1])
                    {
                        (a[j], a[j + 1]) = (a[j + 1], a[j]);
                        m.Swaps++;
                    }
                }
        }
    }
}