#include "problem_2088.h"

bool problem_2088::test() {
    std::vector<std::vector<int>> grid = {{0, 1, 1, 0}, {1, 1, 1, 1}};;

    int expected = 2;

    auto result = countPyramids(grid);

    std::cout << result << std::endl;

    return result == expected;
}

int problem_2088::countPyramids(std::vector<std::vector<int>> &grid) {
    int n = grid.size();
    int m = grid[0].size();
    std::vector td(n, std::vector(m, 0));
    std::vector dt(n, std::vector(m, 0));

    for (int i = 1; i < n; ++i)
    {
        int cur = 0;
        for (int j = 0; j < m; ++j)
        {
            if (grid[i][j] == 1)
                cur++;
            else
                cur = 0;
            if (cur >= 3 && grid[i - 1][j - 1] == 1)
                td[i][j] = std::max(1, std::min((cur - 1) / 2, td[i - 1][j - 1] + 1));
        }
    }

    for (int i = n - 2; i >= 0; --i)
    {
        int cur = 0;
        for (int j = 0; j < m; ++j)
        {
            if (grid[i][j] == 1)
                cur++;
            else
                cur = 0;
            if (cur >= 3 && grid[i + 1][j - 1] == 1)
                dt[i][j] = std::max(1, std::min((cur - 1) / 2, dt[i + 1][j - 1] + 1));
        }
    }

    int result = 0;
    for (int i = 0; i < n; ++i)
    {
        for (int j = 0; j < m; ++j)
        {
            result += td[i][j];
            result += dt[i][j];
        }
    }

    return result;
}
