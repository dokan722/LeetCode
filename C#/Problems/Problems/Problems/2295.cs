using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _2295 : IProblem
    {
        public bool Test()
        {
            int[] nums = new int[] { 1, 2, 4, 6 };
            int[][] operations = new int[][] { new int[] { 1, 3 }, new int[] { 4, 7 }, new int[] { 6, 1 } };

            var expected = new[] { 3, 2, 7, 1 };

            var result = ArrayChange(nums, operations);

            Utils.Print1DArray(nums);

            return Utils.Compare1DArrays(expected, nums);
        }
        public int[] ArrayChange(int[] nums, int[][] operations)
        {
            var n = nums.Length;
            var map = new Dictionary<int, int>();
            for (int i = 0; i < n; ++i)
                map[nums[i]] = i;
            foreach (var op in operations)
            {
                var id = map[op[0]];
                nums[id] = op[1];
                map[op[1]] = id;
            }

            return nums;
        }

    }
}
