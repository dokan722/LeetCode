using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _1992 : IProblem
    {
        public bool Test()
        {
            int[][] land = new int[][] { new int[] { 1, 0, 0 }, new int[] { 0, 1, 1 }, new int[] { 0, 1, 1 } };

            var expected = new[] { new[] { 0, 0, 0, 0 }, new[] { 1, 1, 2, 2 } };

            var result = FindFarmland(land);

            Utils.Print2DArray(result);

            return Utils.Compare2DArrays(expected, result);
        }

        public int[][] FindFarmland(int[][] land)
        {
            var n = land.Length;
            var m = land[0].Length;
            var result = new List<int[]>();
            for (int i = 0; i <= n; ++i)
            {
                for (int j = 0; j <= m; ++j)
                {
                    var left = j > 0 && i < n ? land[i][j - 1] : 0;
                    var up = i > 0 && j < m ? land[i - 1][j] : 0;
                    var diag = i > 0 && j > 0 ? land[i - 1][j - 1] : 0;
                    var cur = i < n && j < m ? land[i][j] : 0;
                    if (cur == 1)
                    {
                        land[i][j] = (left / 1000 + 1) * 1000 + up % 1000 + 1;
                    }
                    if (left == 0 && up == 0 && diag != 0)
                    {
                        result.Add(new[] { i - diag % 1000, j - diag / 1000, i - 1, j - 1 });
                    }
                }
            }

            return result.ToArray();
        }
    }
}
