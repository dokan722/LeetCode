import heapq
import math
import sys

from utils import print1DArray, print2DArray
from typing import List, Set, Optional
from collections import Counter

from .problem import Problem


class Problem1535(Problem):
    def test(self) -> bool:
        arr = [2, 1, 3, 5, 4, 6, 7]
        k = 2

        expceted = 5

        result = self.getWinner(arr, k)

        print(result)

        return result == expceted

    def getWinner(self, arr: list[int], k: int) -> int:
        n = len(arr)
        cur = arr[0]
        streak = 0
        for i in range(1, n):
            if cur > arr[i]:
                streak += 1
            else:
                streak = 1
                cur = arr[i]
            if streak >= k:
                return cur

        return cur