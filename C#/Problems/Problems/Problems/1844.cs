using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _1844 : IProblem
    {
        public bool Test()
        {
            var s = "a1c1e1";

            var expected = "abcdef";

            var result = ReplaceDigits(s);

            Console.WriteLine(result);

            return result == expected;
        }

        public string ReplaceDigits(string s)
        {
            var n = s.Length;
            var shifted = s.ToCharArray();
            for (int i = 0; i < n - 1; i += 2)
            {
                shifted[i + 1] = (char)(shifted[i] + shifted[i + 1] - '0');
            }

            return new string(shifted);
        }
    }
}
