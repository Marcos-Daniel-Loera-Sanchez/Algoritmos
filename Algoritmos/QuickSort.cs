using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    public static class QuickSort
    {
        public static void Sort(int[] a, SortMetrics m) => Quick(a, 0, a.Length - 1, m);
        private static void Quick(int[] a, int l, int r, SortMetrics m)
        {
            if (l >= r) return;
            int p = a[(l + r) / 2], i = l, j = r;
            while (i <= j)
            {
                while (a[i] < p) { i++; m.Comparisons++; }
                while (a[j] > p) { j--; m.Comparisons++; }
                if (i <= j)
                {
                    (a[i], a[j]) = (a[j], a[i]); m.Swaps++; i++; j--;
                }
            }
            Quick(a, l, j, m); Quick(a, i, r, m);
        }
    }
}
