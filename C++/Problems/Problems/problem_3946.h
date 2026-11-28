#ifndef PROBLEMS_PROBLEM_3946_H
#define PROBLEMS_PROBLEM_3946_H

#include "../problem.h"
#include <string>
#include <vector>
#include <algorithm>
#include <cmath>
#include<stack>

class problem_3946 : public problem {
public:
    bool test() override;

    int maximumSaleItems(std::vector<std::vector<int>>& items, int budget);
};

#endif //PROBLEMS_PROBLEM_3946_H