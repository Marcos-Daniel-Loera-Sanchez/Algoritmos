using Algoritmos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Algoritmos
{
    public static class SortingCaller
    {
        public static void CallAll(int[] original, TextBox output)
        {
            Run("Bubble Sort", BubbleSort.Sort, original, output);
            Run("Cocktail Sort", CocktailSort.Sort, original, output);
            Run("Selection Sort", SelectionSort.Sort, original, output);
            Run("Insertion Sort", InsertionSort.Sort, original, output);
            Run("Gnome Sort", GnomeSort.Sort, original, output);
            Run("Shell Sort", ShellSort.Sort, original, output);
            Run("Quick Sort", QuickSort.Sort, original, output);
            Run("Heap Sort", HeapSort.Sort, original, output);
            Run("Merge Sort (Direct)", MergeSortDirect.Sort, original, output);
            Run("Merge Sort (Natural)", MergeSortNatural.Sort, original, output);
            Run("Counting Sort", CountingSort.Sort, original, output);
            Run("Radix Sort", RadixSort.Sort, original, output);
            Run("Bucket Sort", BucketSort.Sort, original, output);
        }


        private static void Run(string name, Action<int[], SortMetrics> method, int[] original, TextBox output)
        {
            int[] arr = (int[])original.Clone();
            SortMetrics m = new SortMetrics();
            method(arr, m);
            output.AppendText($"{name}: {string.Join(", ", arr)}\r\n {m}\r\n\r\n");
        }
    }
}
