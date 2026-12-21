import heapq
import math
import sys

from utils import print1DArray, print2DArray
from typing import List, Set, Optional
from collections import Counter

from .problem import Problem


class Problem3941(Problem):
    def test(self) -> bool:
        password = "aA1!"

        expected = 11

        result = self.passwordStrength(password)

        print(result)

        return result == expected

    def passwordStrength(self, password: str) -> int:
        present = [False] * 128
        result = 0
        for l in password:
            c = ord(l)
            if present[c]:
                continue
            if c >= ord('a') and c <= ord('z'):
                result += 1
            elif c >= ord('A') and c <= ord('Z'):
                result += 2
            elif c >= ord('0') and c <= ord('9'):
                result += 3
            else:
                result += 5
            present[c] = True


        return result