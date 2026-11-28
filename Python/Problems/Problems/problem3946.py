import heapq
import math
import sys

from utils import print1DArray, print2DArray
from typing import List, Set, Optional
from collections import Counter

from .problem import Problem


class Problem3946(Problem):
    def test(self) -> bool:
        items = [[6, 2], [2, 6], [3, 4]]
        budget = 9

        expected = 4

        result = self.maximumSaleItems(items, budget)

        print(result)

        return result == expected

    def maximumSaleItems(self, items: List[List[int]], budget: int) -> int:
        dp = [0] * (budget + 1)
        cheapest = sys.maxsize
        for item in items:
            factor = item[0]
            price = item[1]
            cheapest = min(cheapest, price)
            value = 0
            for it in items:
                if it[0] % factor == 0:
                    value += 1
            for i in range(budget, price - 1, - 1):
                dp[i] = max(dp[i], dp[i - price] + value)
        result = 0
        for i in range(budget + 1):
            result = max(result, dp[i] + (budget - i) // cheapest)
        return result