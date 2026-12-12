using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _2086 : IProblem
    {
        public bool Test()
        {
            var hamsters = "H..H";

            var expected = 2;

            var result = MinimumBuckets(hamsters);

            Console.WriteLine(result);

            return result == expected;
        }

        public int MinimumBuckets(string hamsters)
        {
            var n = hamsters.Length;
            var lastBucket = -1;
            var result = 0;
            if (hamsters[0] == 'H')
            {
                if (n == 1 || hamsters[1] == 'H')
                    return -1;
                lastBucket = 1;
                result = 1;
            }


            for (int i = 1; i < n - 1; ++i)
            {
                if (hamsters[i] == 'H')
                {
                    if (lastBucket == i - 1)
                        continue;
                    if (hamsters[i + 1] != 'H')
                    {
                        lastBucket = i + 1;
                        i++;
                        result++;
                    }
                    else if (hamsters[i - 1] != 'H')
                    {
                        lastBucket = i - 1;
                        result++;
                    }
                    else
                        return -1;
                }
            }
            if (hamsters[n - 1] == 'H')
            {
                if (hamsters[n - 2] == 'H')
                    return -1;
                if (lastBucket != n - 2)
                    result++;
            }

            return result;
        }
    }
}
