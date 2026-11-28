using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _1170 : IProblem
    {
        public bool Test()
        {
            var queries = new[] { "bbb", "cc" };
            var words = new[] { "a", "aa", "aaa", "aaaa" };

            var expected = new[] { 1, 2 };

            var result = NumSmallerByFrequency(queries, words);

            Utils.Print1DArray(expected);

            return Utils.Compare1DArrays(expected, result);
        }

        public int[] NumSmallerByFrequency(string[] queries, string[] words)
        {
            var wl = 12;
            var lengths = new int[wl];
            foreach (var word in words)
            {
                var count = 0;
                var mn = 'z';
                foreach (var c in word)
                {
                    if (c < mn)
                    {
                        mn = c;
                        count = 1;
                    }
                    else if (c == mn)
                        count++;
                }
                lengths[count]++;
            }
            var prefs = new int[wl];
            for (int i = wl - 2; i >= 0; --i)
                prefs[i] = prefs[i + 1] + lengths[i];
            var m = queries.Length;
            var result = new int[m];
            for (int i = 0; i < m; ++i)
            {
                var word = queries[i];
                var count = 0;
                var mn = 'z';
                foreach (var c in word)
                {
                    if (c < mn)
                    {
                        mn = c;
                        count = 1;
                    }
                    else if (c == mn)
                        count++;
                }
                result[i] = prefs[count + 1];
            }
            return result;
        }
    }
}
