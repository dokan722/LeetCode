import heapq
import math
import sys

from utils import print1DArray, print2DArray
from typing import List, Set, Optional
from collections import Counter

from .problem import Problem


class Problem2088(Problem):
    def test(self) -> bool:
        grid = [[0, 1, 1, 0], [1, 1, 1, 1]]

        expected = 2

        result = self.countPyramids(grid)

        print(result)

        return result == expected

    def countPyramids(self, grid: list[list[int]]) -> int:
        n = len(grid)
        m = len(grid[0])
        td = [[0 for _ in range(m)] for _ in range(n)]
        dt = [[0 for _ in range(m)] for _ in range(n)]


        for i in range(1, n):
            cur = 0
            for j in range(m):
                if grid[i][j] == 1:
                    cur += 1
                else:
                    cur = 0
                if cur >= 3 and grid[i - 1][j - 1] == 1:
                    td[i][j] = max(1, min((cur - 1) // 2, td[i - 1][j - 1] + 1))

        for i in range(n - 2, -1, -1):
            cur = 0
            for j in range(m):
                if grid[i][j] == 1:
                    cur += 1
                else:
                    cur = 0
                if cur >= 3 and grid[i + 1][j - 1] == 1:
                    dt[i][j] = max(1, min((cur - 1) // 2, dt[i + 1][j - 1] + 1))

        result = 0
        for i in range(n):
            for j in range(m):
                result += td[i][j]
                result += dt[i][j]

        return result