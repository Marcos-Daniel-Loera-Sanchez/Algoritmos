using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    public static class InsertionSort
    {
        public static void Sort(int[] a, SortMetrics m)
        {
            for (int i = 1; i < a.Length; i++)
            {
                int key = a[i];
                int j = i - 1;
                while (j >= 0)
                {
                    m.Steps++; m.Comparisons++;
                    if (a[j] > key)
                    {
                        a[j + 1] = a[j]; m.Swaps++; j--;
                    }
                    else break;
                }
                a[j + 1] = key;
            }
        }
    }
}
