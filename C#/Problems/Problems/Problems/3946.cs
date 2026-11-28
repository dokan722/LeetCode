using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _3946 : IProblem
    {
        public bool Test()
        {
            int[][] items = new int[][] { new int[] { 6, 2 }, new int[] { 2, 6 }, new int[] { 3, 4 } };
            int budget = 9;

            var expected = 4;

            var result = MaximumSaleItems(items, budget);

            Console.WriteLine(result);

            return result == expected;
        }

        public int MaximumSaleItems(int[][] items, int budget)
        {
            var dp = new int[budget + 1];
            var cheapest = int.MaxValue;
            foreach (var item in items)
            {
                var factor = item[0];
                var price = item[1];
                cheapest = Math.Min(cheapest, price);
                var value = 0;
                foreach (var it in items)
                {
                    if (it[0] % factor == 0)
                        value++;
                }
                for (int i = budget; i >= price; --i)
                    dp[i] = Math.Max(dp[i], dp[i - price] + value);
            }
            var result = 0;
            for (int i = 0; i <= budget; ++i)
                result = Math.Max(result, dp[i] + (budget - i) / cheapest);
            return result;
        }
    }
}
