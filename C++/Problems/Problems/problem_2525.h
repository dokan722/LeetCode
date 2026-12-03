#ifndef PROBLEMS_PROBLEM_2525_H
#define PROBLEMS_PROBLEM_2525_H

#include "../problem.h"
#include <string>
#include <vector>
#include <algorithm>
#include <cmath>
#include<stack>

class problem_2525 : public problem {
public:
    bool test() override;

    std::string categorizeBox(int length, int width, int height, int mass);
};

#endif //PROBLEMS_PROBLEM_2525_H