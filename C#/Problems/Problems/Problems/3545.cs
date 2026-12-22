using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _3545 : IProblem
    {
        public bool Test()
        {
            var s = "abc";
            var k = 2;

            var expected = 1;

            var result = MinDeletion(s, k);

            Console.WriteLine(result);

            return result == expected;
        }

        public int MinDeletion(string s, int k)
        {
            var n = s.Length;
            var counts = new int[26];
            foreach (var c in s)
                counts[c - 'a']++;
            Array.Sort(counts);
            var rem = 0;
            for (int i = 0; i < k; ++i)
                rem += counts[25 - i];
            return n - rem;
        }
    }
}
