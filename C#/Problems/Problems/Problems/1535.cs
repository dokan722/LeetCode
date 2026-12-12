using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _1535 : IProblem
    {
        public bool Test()
        {
            var arr = new[] { 2, 1, 3, 5, 4, 6, 7 };
            var k = 2;

            var expceted = 5;

            var result = GetWinner(arr, k);

            Console.WriteLine(result);

            return result == expceted;
        }

        public int GetWinner(int[] arr, int k)
        {
            var n = arr.Length;
            var cur = arr[0];
            var streak = 0;
            for (int i = 1; i < n; ++i)
            {
                if (cur > arr[i])
                    streak++;
                else
                {
                    streak = 1;
                    cur = arr[i];
                }
                if (streak >= k)
                    return cur;
            }

            return cur;
        }
    }
}
