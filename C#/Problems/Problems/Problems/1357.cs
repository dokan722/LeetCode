using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Problems.Problems
{
    public class _1357 : IProblem
    {
        public bool Test()
        {
            Cashier cashier = new Cashier(3, 50, [1, 2, 3, 4, 5, 6, 7], [100, 200, 300, 400, 300, 200, 100]);
            if (Math.Abs(cashier.GetBill([1, 2], [1, 2]) - 500.0) > 10e-5)
                return false;
            if (Math.Abs(cashier.GetBill([3, 7], [10, 10]) - 4000.0) > 10e-5)
                return false;
            if (Math.Abs(cashier.GetBill([1, 2, 3, 4, 5, 6, 7], [1, 1, 1, 1, 1, 1, 1]) - 800.0) > 10e-5)
                return false;
            if (Math.Abs(cashier.GetBill([4], [10]) - 4000.0) > 10e-5)
                return false;
            if (Math.Abs(cashier.GetBill([7, 3], [10, 10]) - 4000.0) > 10e-5)
                return false;
            if (Math.Abs(cashier.GetBill([7, 5, 3, 1, 6, 4, 2], [10, 10, 10, 9, 9, 9, 7]) - 7350.0) > 10e-5)
                return false;
            if (Math.Abs(cashier.GetBill([2, 3, 5], [5, 3, 2]) - 2500.0) > 10e-5)
                return false;
            return true;
        }

        public class Cashier
        {

            private Dictionary<int, int> _prices;
            private int _client;
            private double _discount;
            private int _n;

            public Cashier(int n, int discount, int[] products, int[] prices)
            {
                _n = n;
                _discount = discount;
                _prices = new();
                var m = products.Length;
                for (int i = 0; i < m; ++i)
                {
                    _prices[products[i]] = prices[i];
                }
            }

            public double GetBill(int[] product, int[] amount)
            {
                _client++;
                var m = product.Length;
                var bill = 0;
                for (int i = 0; i < m; ++i)
                    bill += _prices[product[i]] * amount[i];
                if (_client % _n == 0)
                    return bill * ((100 - _discount) / 100);
                return bill;
            }
        }
    }
}
