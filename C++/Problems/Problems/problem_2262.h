#ifndef PROBLEMS_PROBLEM_2262_H
#define PROBLEMS_PROBLEM_2262_H

#include "../problem.h"
#include <string>
#include <vector>
#include <algorithm>
#include <cmath>
#include<stack>

class problem_2262 : public problem {
public:
    bool test() override;

    long long appealSum(std::string s);
};

#endif //PROBLEMS_PROBLEM_2262_H