import heapq
import math
import sys

from utils import print1DArray, print2DArray
from typing import List, Set, Optional
from collections import Counter

from .problem import Problem


class Problem2525(Problem):
    def test(self) -> bool:
        length = 1000
        width = 35
        height = 700
        mass = 300

        expected = "Heavy"

        result = self.categorizeBox(length, width, height, mass)

        print(result)

        return result == expected

    def categorizeBox(self, length: int, width: int, height: int, mass: int) -> str:
        vol = length * width * height
        bulky = length >= 10000 or width >= 10000 or height >= 10000 or vol >= 1e9
        heavy = mass >= 100
        if bulky and heavy:
            return "Both"
        if bulky:
            return "Bulky"
        if heavy:
            return "Heavy"
        return "Neither"