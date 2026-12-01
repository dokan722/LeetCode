using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _1201 : IProblem
    {
        public bool Test()
        {
            var n = 3;
            var a = 2;
            var b = 3;
            var c = 5;

            var expected = 4;

            var result = NthUglyNumber(n, a, b, c);

            Console.WriteLine(result);

            return expected == result;
        }

        public int NthUglyNumber(int n, int a, int b, int c)
        {
            if (a == b && b == c)
                return a * n;
            var whole = LCM(LCM(a, b), c);
            var first = LCM(a, b);
            var second = LCM(b, c);
            var third = LCM(c, a);
            long l = 1;
            long r = int.MaxValue;
            while (l < r)
            {
                var mid = (l + r) / 2;
                long num;
                if (a == b)
                    num = (mid / a) + (mid / c) - (mid / third);
                else if (b == c)
                    num = (mid / a) + (mid / b) - (mid / first);
                else if (c == a)
                    num = (mid / a) + (mid / b) - (mid / first);
                else
                    num = (mid / a) + (mid / b) + (mid / c) - (mid / first) - (mid / second) - (mid / third) + (mid / whole);
                if (num == n)
                {
                    if (mid % a == 0 || mid % b == 0 || mid % c == 0)
                        return (int)mid;
                    r = mid - 1;
                }
                else if (num < n)
                    l = mid + 1;
                else
                    r = mid - 1;
            }

            return (int)l;
        }

        private long LCM(long a, long b)
        {
            return a * b / GCD(a, b);
        }

        private long GCD(long a, long b)
        {
            return a == 0 ? b : GCD(b % a, a);
        }
    }
}
