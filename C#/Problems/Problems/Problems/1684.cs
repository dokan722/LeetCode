using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _1684 : IProblem
    {
        public bool Test()
        {
            var allowed = "ab";
            var words = new[] { "ad", "bd", "aaab", "baa", "badab" };

            var expected = 2;

            var result = CountConsistentStrings(allowed, words);

            Console.WriteLine(result);

            return result == expected;
        }

        public int CountConsistentStrings(string allowed, string[] words)
        {
            long mask = 0;
            foreach (var c in allowed)
                mask |= 1 << (c - 'a');
            var result = 0;
            foreach (var w in words)
            {
                var valid = true;
                foreach (var c in w)
                {
                    long bit = 1 << (c - 'a');
                    if ((mask & bit) != bit)
                    {
                        valid = false;
                        break;
                    }
                }
                if (valid)
                    result++;
            }
            return result;
        }
    }
}
