using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _3500 : IProblem
    {
        public bool Test()
        {
            int[] nums = new int[] { 3, 1, 4 };
            int[] cost = new int[] { 4, 6, 6 };
            int k = 1;

            var expected = 110;

            var result = MinimumCost(nums, cost, k);

            Console.WriteLine(result);

            return result == expected;
        }
        public long MinimumCost(int[] nums, int[] cost, int k)
        {
            var n = nums.Length;
            var np = new long[n + 1];
            var cp = new long[n + 1];
            for (int i = 1; i <= n; ++i)
            {
                np[i] = np[i - 1] + nums[i - 1];
                cp[i] = cp[i - 1] + cost[i - 1];
            }
            var dp = new long[n + 1];
            Array.Fill(dp, long.MaxValue);
            dp[0] = 0;
            for (int i = 1; i <= n; ++i)
            {
                for (int j = 0; j < i; ++j)
                {
                    long val = dp[j] + np[i] * (cp[i] - cp[j]) + (long)k * (cp[n] - cp[j]);
                    dp[i] = Math.Min(dp[i], val);
                }
            }
            return dp[n];
        }
    }
}
