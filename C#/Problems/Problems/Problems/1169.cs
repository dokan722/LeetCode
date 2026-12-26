using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _1169 : IProblem
    {
        public bool Test()
        {
            string[] transactions = new string[] { "alice,20,800,mtv", "alice,50,100,beijing" };

            var expected = new string[] { "alice,20,800,mtv", "alice,50,100,beijing" };

            var result = InvalidTransactions(transactions);

            Utils.Print1DArray(result);

            return Utils.Compare1DArrays(expected, result);
        }

        public IList<string> InvalidTransactions(string[] transactions)
        {
            var n = transactions.Length;
            var ts = transactions.Select(x => x.Split(',')).Select(x => (Name: x[0], Time: int.Parse(x[1]), Amount: int.Parse(x[2]), City: x[3])).ToArray();
            var marked = new bool[n];
            var result = new List<string>();
            for (int i = 0; i < n; ++i)
            {
                var tran = ts[i];
                if (tran.Amount > 1000)
                {
                    marked[i] = true;
                    continue;
                }
                for (int j = 0; j < n; ++j)
                {
                    if (j == i)
                        continue;
                    var ntran = ts[j];
                    if (tran.Name == ntran.Name && tran.City != ntran.City && Math.Abs(tran.Time - ntran.Time) <= 60)
                    {
                        marked[i] = true;
                        break;
                    }
                }
            }
            for (int i = 0; i < n; ++i)
            {
                if (marked[i])
                    result.Add(transactions[i]);
            }

            return result;
        }
    }
}
