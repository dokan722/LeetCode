using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _2088 : IProblem
    {
        public bool Test()
        {
            int[][] grid = new int[][] { new int[] { 0, 1, 1, 0 }, new int[] { 1, 1, 1, 1 } };

            var expected = 2;

            var result = CountPyramids(grid);

            Console.WriteLine(result);

            return result == expected;
        }

        public int CountPyramids(int[][] grid)
        {
            var n = grid.Length;
            var m = grid[0].Length;
            var td = new int[n][];
            var dt = new int[n][];
            for (int i = 0; i < n; ++i)
            {
                td[i] = new int[m];
                dt[i] = new int[m];
            }

            for (int i = 1; i < n; ++i)
            {
                var cur = 0;
                for (int j = 0; j < m; ++j)
                {
                    if (grid[i][j] == 1)
                        cur++;
                    else
                        cur = 0;
                    if (cur >= 3 && grid[i - 1][j - 1] == 1)
                        td[i][j] = Math.Max(1, Math.Min((cur - 1) / 2, td[i - 1][j - 1] + 1));
                }
            }

            for (int i = n - 2; i >= 0; --i)
            {
                var cur = 0;
                for (int j = 0; j < m; ++j)
                {
                    if (grid[i][j] == 1)
                        cur++;
                    else
                        cur = 0;
                    if (cur >= 3 && grid[i + 1][j - 1] == 1)
                        dt[i][j] = Math.Max(1, Math.Min((cur - 1) / 2, dt[i + 1][j - 1] + 1));
                }
            }

            var result = 0;
            for (int i = 0; i < n; ++i)
            {
                for (int j = 0; j < m; ++j)
                {
                    result += td[i][j];
                    result += dt[i][j];
                }
            }

            return result;
        }
    }
}
