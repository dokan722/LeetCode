#include "problem_344.h"

bool problem_344::test() {
    std::vector s  { 'h', 'e', 'l', 'l', 'o' };

    std::vector expected  { 'o', 'l', 'l', 'e', 'h' };

    reverseString(s);

    print1DVector(s);

    return s == expected;
}

void problem_344::reverseString(std::vector<char> &s) {
    int n = s.size();
    for (int i = 0; i < n / 2; ++i) {
        std::swap(s[i], s[n - i - 1]);
    }
}
