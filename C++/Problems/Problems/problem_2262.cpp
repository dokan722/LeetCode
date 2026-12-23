#include "problem_2262.h"

bool problem_2262::test() {
    std::string s = "abbca";

    int expected = 28;

    auto result = appealSum(s);

    std::cout << result << std::endl;

    return result == expected;
}

long long problem_2262::appealSum(std::string s) {
    int n = s.size();
    std::vector last(26, -1);
    long long result = 0;
    long long cur = 0;
    for (int i = 0; i < n; ++i)
    {
        cur += i - last[s[i] - 'a'];
        result += cur;
        last[s[i] - 'a'] = i;
    }
    return result;
}
