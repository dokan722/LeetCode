using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _532 : IProblem
    {
        public bool Test()
        {
            int[] nums = new int[] { 3, 1, 4, 1, 5 };
            int k = 2;

            var expected = 2;

            var result = FindPairs(nums, k);

            Console.WriteLine(result);

            return result == expected;
        }

        public int FindPairs(int[] nums, int k)
        {
            var result = 0;
            if (k != 0)
            {
                var present = nums.ToHashSet();
                foreach (var num in present)
                {
                    if (present.Contains(num - k))
                        result++;
                    if (present.Contains(num + k))
                        result++;
                }
            }
            else
            {
                var counts = new Dictionary<int, int>();
                foreach (var num in nums)
                {
                    if (!counts.ContainsKey(num))
                        counts[num] = 0;
                    counts[num]++;
                    if (counts[num] == 2)
                        result++;
                }
                return result;
            }

            return result / 2;
        }
    }
}
