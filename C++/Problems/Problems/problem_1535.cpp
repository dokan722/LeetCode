#include "problem_1535.h"

bool problem_1535::test() {
    std::vector arr  { 2, 1, 3, 5, 4, 6, 7 };
    int k = 2;

    int expceted = 5;

    auto result = getWinner(arr, k);

    std::cout << result << std::endl;

    return result == expceted;
}

int problem_1535::getWinner(std::vector<int> &arr, int k) {
    int n = arr.size();
    int cur = arr[0];
    int streak = 0;
    for (int i = 1; i < n; ++i)
    {
        if (cur > arr[i])
            streak++;
        else
        {
            streak = 1;
            cur = arr[i];
        }
        if (streak >= k)
            return cur;
    }

    return cur;
}
