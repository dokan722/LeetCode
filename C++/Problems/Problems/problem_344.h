#ifndef PROBLEMS_PROBLEM_344_H
#define PROBLEMS_PROBLEM_344_H

#include "../problem.h"
#include <string>
#include <vector>
#include <algorithm>
#include <cmath>
#include<stack>

class problem_344 : public problem {
public:
    bool test() override;

    void reverseString(std::vector<char>& s);
};

#endif //PROBLEMS_PROBLEM_344_H