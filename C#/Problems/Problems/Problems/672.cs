using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _672 : IProblem
    {
        public bool Test()
        {
            var n = 1;
            var presses = 1;

            var expected = 2;

            var result = FlipLights(n, presses);

            Console.WriteLine(result);

            return result == expected;
        }

        public int FlipLights(int n, int presses)
        {
            if (presses == 0 || n == 0) return 1;
            if (n == 1) return 2;
            if (n == 2) return presses == 1 ? 3 : 4;
            if (presses == 1) return 4;
            return presses == 2 ? 7 : 8;
        }
    }
}
