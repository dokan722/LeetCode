using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _2301 : IProblem
    {
        public bool Test()
        {
            string s = "Fool33tbaR";
            string sub = "leetd";
            char[][] mappings = new char[][] { new char[] { 'e', '3' }, new char[] { 't', '7' }, new char[] { 't', '8' }, new char[] { 'd', 'b' }, new char[] { 'p', 'b' } };

            var expected = true;

            var result = MatchReplacement(s, sub, mappings);

            return expected == result;
        }

        public bool MatchReplacement(string s, string sub, char[][] mappings)
        {
            var n = s.Length;
            var m = sub.Length;
            var poss = new long[62];
            foreach (var map in mappings)
                poss[GetCharId(map[0])] |= 1L << (GetCharId(map[1]));
            for (int i = 0; i < n - m + 1; ++i)
            {
                var works = true;
                for (int j = 0; j < m; ++j)
                {
                    if (s[i + j] == sub[j])
                        continue;
                    var subId = GetCharId(sub[j]);
                    var reqId = GetCharId(s[i + j]);
                    if ((poss[subId] & (1L << reqId)) != 0)
                        continue;
                    works = false;
                }
                if (works)
                    return true;
            }

            return false;
        }

        private int GetCharId(char c)
        {
            if (c <= '9')
                return c - '0';
            if (c <= 'Z')
                return c - 'A' + 10;
            return c - 'a' + 36;
        }
    }
}
