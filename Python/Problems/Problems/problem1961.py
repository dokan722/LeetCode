import heapq
import math
import sys

from utils import print1DArray, print2DArray
from typing import List, Set, Optional
from collections import Counter

from .problem import Problem


class Problem1961(Problem):
    def test(self) -> bool:
        s = "iloveleetcode"
        words = ["i", "love", "leetcode", "apples"]

        expected = True

        result = self.isPrefixString(s, words)

        return expected == result

    def isPrefixString(self, s: str, words: list[str]) -> bool:
        n = len(s)
        cur = 0
        for word in words:
            m = len(word)
            for i in range(m):
                if word[i] == s[cur]:
                    cur += 1
                else:
                    return False
                if cur == n:
                    if i == m - 1:
                        return True
                    return False

        return False