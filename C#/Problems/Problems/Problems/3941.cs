using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _3941 : IProblem
    {
        public bool Test()
        {
            var password = "aA1!";

            var expected = 11;

            var result = PasswordStrength(password);

            Console.WriteLine(result);

            return result == expected;
        }

        public int PasswordStrength(string password)
        {
            var present = new bool[128];
            var result = 0;
            foreach (var c in password)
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
    }
}
