using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _1202 : IProblem
    {
        public bool Test()
        {
            var s = "dcab";
            var pairs = new[] { new[] { 0, 3 }, new[] { 1, 2 } };

            var expected = "bacd";

            var result = SmallestStringWithSwaps(s, pairs);

            Console.WriteLine(result);

            return result == expected;
        }

        public string SmallestStringWithSwaps(string s, IList<IList<int>> pairs)
        {
            var n = s.Length;
            var fu = Enumerable.Range(0, n).ToArray();
            foreach (var pair in pairs)
            {
                Union(fu, pair[0], pair[1]);
            }
            var sets = new Dictionary<int, List<int>>();
            for (int i = 0; i < n; ++i)
            {
                var p = Find(fu, i);
                if (!sets.ContainsKey(p.P))
                    sets[p.P] = new List<int>();
                sets[p.P].Add(i);
            }
            var sorted = new char[n];
            foreach (var (_, set) in sets)
            {
                var sset = set.OrderBy(x => s[x]).ToArray();
                for (int i = 0; i < set.Count; ++i)
                {
                    sorted[set[i]] = s[sset[i]];
                }
            }

            return new string(sorted);
        }

        private (int P, int N) Find(int[] fu, int x)
        {
            if (fu[x] == x)
                return (x, 0);
            var p = Find(fu, fu[x]);
            return (p.P, p.N + 1);
        }

        private void Union(int[] fu, int x, int y)
        {
            var px = Find(fu, x);
            var py = Find(fu, y);
            if (px.N > py.N)
                fu[py.P] = px.P;
            else
                fu[px.P] = py.P;
        }
    }
}
