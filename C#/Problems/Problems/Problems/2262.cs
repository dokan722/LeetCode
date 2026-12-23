using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _2262 : IProblem
    {
        public bool Test()
        {
            var s = "abbca";

            var expected = 28;

            var result = AppealSum(s);

            Console.WriteLine(result);

            return result == expected;
        }

        public long AppealSum(string s)
        {
            var n = s.Length;
            var last = new int[26];
            Array.Fill(last, -1);
            long result = 0;
            long cur = 0;
            for (int i = 0; i < n; ++i)
            {
                cur += i - last[s[i] - 'a'];
                result += cur;
                last[s[i] - 'a'] = i;
            }
            return result;
        }
    }
}
