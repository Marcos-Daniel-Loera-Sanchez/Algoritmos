using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    public static class MergeSortDirect
    {
        public static void Sort(int[] a, SortMetrics m)
        {
            if (a.Length <= 1) return;
            int mid = a.Length / 2;
            int[] l = a.Take(mid).ToArray();
            int[] r = a.Skip(mid).ToArray();
            Sort(l, m); Sort(r, m);
            Merge(a, l, r, m);
        }
        private static void Merge(int[] a, int[] l, int[] r, SortMetrics m)
        {
            int i = 0, j = 0, k = 0;
            while (i < l.Length && j < r.Length)
            {
                m.Comparisons++; m.Steps++;
                a[k++] = l[i] <= r[j] ? l[i++] : r[j++];
            }
            while (i < l.Length) a[k++] = l[i++];
            while (j < r.Length) a[k++] = r[j++];
        }
    }
}
