using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    public static class ShellSort
    {
        public static void Sort(int[] a, SortMetrics m)
        {
            for (int gap = a.Length / 2; gap > 0; gap /= 2)
                for (int i = gap; i < a.Length; i++)
                {
                    int temp = a[i]; int j;
                    for (j = i; j >= gap; j -= gap)
                    {
                        m.Steps++; m.Comparisons++;
                        if (a[j - gap] > temp) { a[j] = a[j - gap]; m.Swaps++; }
                        else break;
                    }
                    a[j] = temp;
                }
        }
    }
}