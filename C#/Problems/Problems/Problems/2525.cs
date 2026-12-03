using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _2525 : IProblem
    {
        public bool Test()
        {
            var length = 1000;
            var width = 35;
            var height = 700;
            var mass = 300;

            var expected = "Heavy";

            var result = CategorizeBox(length, width, height, mass);

            Console.WriteLine(result);

            return result == expected;
        }

        public string CategorizeBox(int length, int width, int height, int mass)
        {
            long vol = (long)length * width * height;
            var bulky = length >= 10000 || width >= 10000 || height >= 10000 || vol >= 1e9;
            var heavy = mass >= 100;
            if (bulky && heavy)
                return "Both";
            if (bulky)
                return "Bulky";
            if (heavy)
                return "Heavy";
            return "Neither";
        }
    }
}
