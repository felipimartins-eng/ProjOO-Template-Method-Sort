using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template_Method_Sort.Comparers
{
    internal class CharSizeComp : Comparer<string>
    {
        public override int Compare(string? a, string? b)
        {
            if (a == null && b == null) return 0;
            if (a == null) return 1;
            if (b == null) return -1;
            int lenX = a.Length;
            int lenY = b.Length;
            return lenX.CompareTo(lenY);
        }
    }
}
