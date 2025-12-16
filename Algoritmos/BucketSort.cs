using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{

    public static class BucketSort
    {
        public static void Sort(int[] a, SortMetrics m)
        {
            int n = a.Length;
            int max = a[0];

            for (int i = 1; i < n; i++)
            {
                m.Comparisons++;
                if (a[i] > max) max = a[i];
            }

            int bucketCount = 5;
            List<int>[] buckets = new List<int>[bucketCount];

            for (int i = 0; i < bucketCount; i++)
                buckets[i] = new List<int>();

            // Distribuir en cubetas
            for (int i = 0; i < n; i++)
            {
                m.Steps++;
                int index = a[i] * bucketCount / (max + 1);
                buckets[index].Add(a[i]);
            }

            // Ordenar cada cubeta (Insertion Sort)
            int k = 0;
            foreach (var bucket in buckets)
            {
                for (int i = 1; i < bucket.Count; i++)
                {
                    int key = bucket[i];
                    int j = i - 1;

                    while (j >= 0)
                    {
                        m.Comparisons++;
                        m.Steps++;

                        if (bucket[j] > key)
                        {
                            bucket[j + 1] = bucket[j];
                            m.Swaps++;
                            j--;
                        }
                        else break;
                    }
                    bucket[j + 1] = key;
                }

                // Copiar al arreglo original
                foreach (int val in bucket)
                {
                    m.Steps++;
                    a[k++] = val;
                }
            }
        }
    }
}
