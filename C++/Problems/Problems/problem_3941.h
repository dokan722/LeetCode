#ifndef PROBLEMS_PROBLEM_1941_H
#define PROBLEMS_PROBLEM_1941_H

#include "../problem.h"
#include <string>
#include <vector>
#include <algorithm>
#include <cmath>
#include<stack>

class problem_3941 : public problem {
public:
    bool test() override;

    int passwordStrength(std::string password);
};

#endif //PROBLEMS_PROBLEM_1941_H