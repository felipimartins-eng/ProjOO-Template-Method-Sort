using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Template_Method_Sort.Comparers
{
    internal class LastCharComp : Comparer<string>
    {
        public override int Compare(string? a, string? b)
        {
            if (a == null && b == null) return 0;
            if (a == null) return -1;
            if (b == null) return 1;

            if (a.Length == 0 && b.Length == 0) return 0;
            if (a.Length == 0) return -1;
            if (b.Length == 0) return 1;

            char lastX = a.Last();
            char lastY = b.Last();
            int res = lastX.CompareTo(lastY);

            if (res == 0) // o codigo entrou em loop uma hora, entao vou forcar uma saida
            {
                return string.Compare(a, b, StringComparison.Ordinal);
            }

            return res;
        }
    }
}
