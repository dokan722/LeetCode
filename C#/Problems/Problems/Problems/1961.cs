using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _1961 : IProblem
    {
        public bool Test()
        {
            string s = "iloveleetcode";
            string[] words = new string[] { "i", "love", "leetcode", "apples" };

            var expected = true;

            var result = IsPrefixString(s, words);

            return expected == result;
        }

        public bool IsPrefixString(string s, string[] words)
        {
            var n = s.Length;
            var cur = 0;
            foreach (var word in words)
            {
                var m = word.Length;
                for (int i = 0; i < m; ++i)
                {
                    if (word[i] == s[cur])
                        cur++;
                    else
                        return false;
                    if (cur == n)
                    {
                        if (i == m - 1)
                            return true;
                        return false;
                    }
                }
            }

            return false;
        }
    }
}
