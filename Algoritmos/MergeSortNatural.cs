using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    public static class MergeSortNatural
    {
        public static void Sort(int[] a, SortMetrics m)
        {
            int[] temp = new int[a.Length]; bool sorted;
            do
            {
                sorted = true; int left = 0;
                while (left < a.Length - 1)
                {
                    int mid = left;
                    while (mid < a.Length - 1 && a[mid] <= a[mid + 1]) mid++;
                    if (mid == a.Length - 1) break;
                    int right = mid + 1;
                    while (right < a.Length - 1 && a[right] <= a[right + 1]) right++;
                    Merge(a, temp, left, mid, right, m);
                    sorted = false; left = right + 1;
                }
            } while (!sorted);
        }
        private static void Merge(int[] a, int[] t, int l, int m, int r, SortMetrics sm)
        {
            int i = l, j = m + 1, k = l;
            while (i <= m && j <= r)
            {
                sm.Comparisons++; sm.Steps++;
                t[k++] = a[i] <= a[j] ? a[i++] : a[j++];
            }
            while (i <= m) t[k++] = a[i++];
            while (j <= r) t[k++] = a[j++];
            for (int x = l; x <= r; x++) a[x] = t[x];
        }
    }
}
