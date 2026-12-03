#include "problem_2525.h"

bool problem_2525::test() {
    int length = 1000;
    int width = 35;
    int height = 700;
    int mass = 300;

    std::string expected = "Heavy";

    auto result = categorizeBox(length, width, height, mass);

    std::cout << result << std::endl;

    return result == expected;
}

std::string problem_2525::categorizeBox(int length, int width, int height, int mass) {
    long long vol = (long long)length * width * height;
    bool bulky = length >= 10000 || width >= 10000 || height >= 10000 || vol >= 1e9;
    bool heavy = mass >= 100;
    if (bulky && heavy)
        return "Both";
    if (bulky)
        return "Bulky";
    if (heavy)
        return "Heavy";
    return "Neither";
}
