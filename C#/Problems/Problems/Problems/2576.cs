using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _2576 : IProblem
    {
        public bool Test()
        {
            var nums = new[] { 3, 5, 2, 4 };

            var expcted = 2;

            var result = MaxNumOfMarkedIndices(nums);

            Console.WriteLine(result);

            return result == expcted;
        }

        public int MaxNumOfMarkedIndices(int[] nums)
        {
            var n = nums.Length;
            Array.Sort(nums);
            var pairs = 0;
            var r = n / 2;
            for (int i = 0; i < n / 2; ++i)
            {
                while (r < n && nums[r] < 2 * nums[i])
                    r++;
                if (r >= n)
                    break;
                pairs++;
                r++;
            }

            return pairs * 2;
        }

        public int MaxNumOfMarkedIndicesOvercomplicated(int[] nums)
        {
            var n = nums.Length;
            var result = 0;
            var marked = new int[n];
            Array.Sort(nums);
            var r = 1;
            var firstFree = 0;
            for (int i = 0; i < n; ++i)
            {
                if (marked[i] != 0)
                {
                    while (firstFree < n && (firstFree <= i || marked[firstFree] != 0))
                        firstFree++;
                    if (firstFree >= n)
                        continue;
                    marked[firstFree] = marked[i];
                }
                while (r < n && (r <= i || marked[r] != 0 || nums[r] < 2 * nums[i]))
                    r++;
                if (r >= n)
                    break;
                marked[r] = nums[i];
                r++;
                result += 2;
            }
            return result;
        }
    }
}
