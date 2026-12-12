#ifndef PROBLEMS_PROBLEM_1535_H
#define PROBLEMS_PROBLEM_1535_H

#include "../problem.h"
#include <string>
#include <vector>
#include <algorithm>
#include <cmath>
#include<stack>

class problem_1535 : public problem {
public:
    bool test() override;

    int getWinner(std::vector<int>& arr, int k);
};

#endif //PROBLEMS_PROBLEM_1535_H