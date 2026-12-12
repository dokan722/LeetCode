using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _3340 : IProblem
    {
        public bool Test()
        {
            var num = "1234";

            var expected = false;

            var result = IsBalanced(num);

            return result == expected;
        }

        public bool IsBalanced(string num)
        {
            var n = num.Length;
            var odd = 0;
            var even = 0;
            for (int i = 0; i < n; ++i)
            {
                if ((i & 1) == 0)
                    even += num[i] - '0';
                else
                    odd += num[i] - '0';
            }
            return odd == even;
        }
    }
}
