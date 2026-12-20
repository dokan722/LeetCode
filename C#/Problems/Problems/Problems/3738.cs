using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _3738 : IProblem
    {
        public bool Test()
        {
            int[] nums = new int[] { 1, 2, 3, 1, 2 };

            var expected = 4;

            var result = LongestSubarray(nums);

            Console.WriteLine(result);

            return result == expected;
        }

        public int LongestSubarray(int[] nums)
        {
            var n = nums.Length;
            var zero = new int[n];
            var one = new int[n];
            zero[0] = 1;
            one[0] = 1;
            var cur = int.MinValue;
            for (int i = 1; i < n; ++i)
            {
                if (nums[i] >= nums[i - 1])
                    zero[i] = zero[i - 1] + 1;
                else
                    zero[i] = 1;
                if (nums[i] >= cur)
                {
                    one[i] = one[i - 1] + 1;
                    cur = nums[i];
                }
                else
                {
                    if (zero[i - 1] == 1)
                    {
                        one[i] = 2;
                        cur = Math.Min(nums[i], nums[i - 1]);
                    }
                    else if (nums[i - 2] <= nums[i])
                    {
                        one[i] = zero[i - 1] + 1;
                        cur = nums[i];
                    }
                    else
                    {
                        one[i] = zero[i - 1] + 1;
                        cur = nums[i - 1];
                    }

                }

            }
            if (zero[n - 1] == n)
                return n;
            var mo = 0;
            var mz = 0;
            for (int i = 0; i < n; ++i)
            {
                mo = Math.Max(mo, one[i]);
                mz = Math.Max(mz, zero[i]);
            }
            return Math.Max(mo, mz + 1);
        }
    }
}
