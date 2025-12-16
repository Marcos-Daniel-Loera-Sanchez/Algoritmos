using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    public static class HeapSort
    {
        public static void Sort(int[] a, SortMetrics m)
        {
            for (int i = a.Length / 2 - 1; i >= 0; i--) Heapify(a, a.Length, i, m);
            for (int i = a.Length - 1; i > 0; i--)
            {
                (a[0], a[i]) = (a[i], a[0]); m.Swaps++;
                Heapify(a, i, 0, m);
            }
        }
        private static void Heapify(int[] a, int n, int i, SortMetrics m)
        {
            int largest = i, l = 2 * i + 1, r = 2 * i + 2;
            if (l < n) { m.Comparisons++; if (a[l] > a[largest]) largest = l; }
            if (r < n) { m.Comparisons++; if (a[r] > a[largest]) largest = r; }
            if (largest != i)
            {
                (a[i], a[largest]) = (a[largest], a[i]); m.Swaps++;
                Heapify(a, n, largest, m);
            }
        }
    }
}
