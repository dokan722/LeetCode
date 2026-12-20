using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _2148 : IProblem
    {
        public bool Test()
        {
            int[] nums = new int[] { 11, 7, 2, 15 };

            var expected = 2;

            var result = CountElements(nums);

            Console.WriteLine(result);

            return result == expected;
        }

        public int CountElements(int[] nums)
        {
            var mx = nums[0];
            var mxc = 0;
            var mn = nums[0];
            var mnc = 0;
            foreach (var num in nums)
            {
                if (num < mn)
                {
                    mn = num;
                    mnc = 1;
                }
                else if (num == mn)
                    mnc++;
                if (num > mx)
                {
                    mx = num;
                    mxc = 1;
                }
                else if (num == mx)
                    mxc++;
            }

            return Math.Max(0, nums.Length - mxc - mnc);
        }
    }
}
