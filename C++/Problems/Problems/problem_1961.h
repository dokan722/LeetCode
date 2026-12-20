#ifndef PROBLEMS_PROBLEM_1961_H
#define PROBLEMS_PROBLEM_1961_H

#include "../problem.h"
#include <string>
#include <vector>
#include <algorithm>
#include <cmath>
#include<stack>

class problem_1961 : public problem {
public:
    bool test() override;

    bool isPrefixString(std::string s, std::vector<std::string>& words);
};

#endif //PROBLEMS_PROBLEM_1961_H