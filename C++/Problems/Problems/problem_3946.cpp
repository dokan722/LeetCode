#include "problem_3946.h"

bool problem_3946::test() {
    std::vector<std::vector<int>> items {  { 6, 2 }, { 2, 6 }, { 3, 4 } };
    int budget = 9;

    int expected = 4;

    auto result = maximumSaleItems(items, budget);

    std::cout << result << std::endl;

    return result == expected;
}

int problem_3946::maximumSaleItems(std::vector<std::vector<int>> &items, int budget) {
    std::vector dp(budget + 1, 0);
    int cheapest = INT_MAX;
    for (auto item : items)
    {
        int factor = item[0];
        int price = item[1];
        cheapest = std::min(cheapest, price);
        int value = 0;
        for (auto it : items)
        {
            if (it[0] % factor == 0)
                value++;
        }
        for (int i = budget; i >= price; --i)
            dp[i] = std::max(dp[i], dp[i - price] + value);
    }
    int result = 0;
    for (int i = 0; i <= budget; ++i)
        result = std::max(result, dp[i] + (budget - i) / cheapest);
    return result;
}
