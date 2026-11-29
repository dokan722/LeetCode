using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _3884 : IProblem
    {
        public bool Test()
        {
            var s = "abcacbd";

            var expected = 1;

            var result = FirstMatchingIndex(s);

            Console.WriteLine(result);

            return result == expected;
        }

        public int FirstMatchingIndex(string s)
        {
            var n = s.Length;
            var h = (n + 1) / 2;
            for (int i = 0; i < h; ++i)
                if (s[i] == s[n - 1 - i])
                    return i;
            return -1;
        }
    }
}
