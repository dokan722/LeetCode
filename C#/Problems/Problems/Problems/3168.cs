using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _3168 : IProblem
    {
        public bool Test()
        {
            var s = "EEEEEEE";

            var expected = 7;

            var result = MinimumChairs(s);

            Console.WriteLine(result);

            return result == expected;
        }

        public int MinimumChairs(string s)
        {
            var cur = 0;
            var result = 0;
            foreach (var c in s)
            {
                if (c == 'E')
                    cur++;
                else
                    cur--;
                result = Math.Max(result, cur);
            }
            return result;
        }

    }
}
