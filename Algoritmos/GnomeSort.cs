using Algoritmos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    public static class GnomeSort
    {
        public static void Sort(int[] a, SortMetrics m)
        {
            int i = 1;
            while (i < a.Length)
            {
                m.Steps++; m.Comparisons++;
                if (i == 0 || a[i] >= a[i - 1]) i++;
                else { (a[i], a[i - 1]) = (a[i - 1], a[i]); m.Swaps++; i--; }
            }
        }
    }
}