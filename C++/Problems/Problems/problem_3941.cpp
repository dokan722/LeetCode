#include "problem_3941.h"

bool problem_3941::test() {
    std::string password = "aA1!";

    int expected = 11;

    auto result = passwordStrength(password);

    std::cout << result << std::endl;

    return result == expected;
}

int problem_3941::passwordStrength(std::string password) {
    std::vector present(128, false);
    int result = 0;
    for (auto c : password)
    {
        if (present[c])
            continue;
        if (c >= 'a' && c <= 'z')
            result += 1;
        else if (c >= 'A' && c <= 'Z')
            result += 2;
        else if (c >= '0' && c <= '9')
            result += 3;
        else
            result += 5;
        present[c] = true;
    }

    return result;
}
