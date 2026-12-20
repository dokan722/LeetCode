#ifndef PROBLEMS_PROBLEM_2088_H
#define PROBLEMS_PROBLEM_2088_H

#include "../problem.h"
#include <string>
#include <vector>
#include <algorithm>
#include <cmath>
#include<stack>

class problem_2088 : public problem {
public:
    bool test() override;

    int countPyramids(std::vector<std::vector<int>>& grid);
};

#endif //PROBLEMS_PROBLEM_2088_H