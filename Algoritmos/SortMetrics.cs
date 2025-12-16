using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Algoritmos
{
    public class SortMetrics
    {
        public int Steps { get; set; }
        public int Comparisons { get; set; }
        public int Swaps { get; set; }

        public override string ToString()
        {
            return $"Steps={Steps}, Comparisons={Comparisons}, Swaps={Swaps}";
        }
    }
}
