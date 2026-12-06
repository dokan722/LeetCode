using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _344 : IProblem
    {
        public bool Test()
        {
            var s = new[] { 'h', 'e', 'l', 'l', 'o' };

            var expected = new[] { 'o', 'l', 'l', 'e', 'h' };

            ReverseString(s);

            Utils.Print1DArray(s);

            return Utils.Compare1DArrays(expected, s);
        }

        public void ReverseString(char[] s)
        {
            var n = s.Length;
            for (int i = 0; i < n / 2; ++i)
                (s[i], s[n - 1 - i]) = (s[n - 1 - i], s[i]);
            return;
        }
    }
}
