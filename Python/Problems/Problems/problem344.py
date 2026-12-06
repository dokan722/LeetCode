import heapq
import math
import sys

from utils import print1DArray, print2DArray
from typing import List, Set, Optional
from collections import Counter

from .problem import Problem


class Problem344(Problem):
    def test(self) -> bool:
        s = ['h', 'e', 'l', 'l', 'o']

        expected = ['o', 'l', 'l', 'e', 'h']

        self.reverseString(s)

        print1DArray(s)

        return expected == s

    def reverseString(self, s: list[str]) -> None:
        n = len(s)
        for i in range(n // 2):
            (s[i], s[n - 1 - i]) = (s[n - 1 - i], s[i])