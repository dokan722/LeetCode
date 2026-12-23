import heapq
import math
import sys

from utils import print1DArray, print2DArray
from typing import List, Set, Optional
from collections import Counter

from .problem import Problem


class Problem2262(Problem):
    def test(self) -> bool:
        s = "abbca"

        expected = 28

        result = self.appealSum(s)

        print(result)

        return result == expected

    def appealSum(self, s: str) -> int:
        n = len(s)
        last = [-1] * 26
        result = 0
        cur = 0
        for i in range(n):
            c = ord(s[i]) - ord('a')
            cur += i - last[c]
            result += cur
            last[c] = i
        return result