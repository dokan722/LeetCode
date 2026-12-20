#include "problem_1961.h"

bool problem_1961::test() {
    std::string s = "iloveleetcode";
    std::vector<std::string> words { "i", "love", "leetcode", "apples" };

    bool expected = true;

    auto result = isPrefixString(s, words);

    return expected == result;
}

bool problem_1961::isPrefixString(std::string s, std::vector<std::string> &words) {
    int n = s.size();
    int cur = 0;
    for (auto word : words)
    {
        int m = word.size();
        for (int i = 0; i < m; ++i)
        {
            if (word[i] == s[cur])
                cur++;
            else
                return false;
            if (cur == n)
            {
                if (i == m - 1)
                    return true;
                return false;
            }
        }
    }

    return false;
}
