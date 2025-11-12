using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace numerical_methods01
{
    public static class MathFunctions
    {
        public static double FindQn(int n, double x)
        {
            return -1 * Math.Pow(x, 2) * (2 * n + 1) / ((n + 1) * (2 * n + 3));
        }

        public static double FindSumOfQn(double x, double eps) {
            int n = 0;
            double q = FindQn(n, x);
            double term = 1;
            double res = 0;
            
            while (Math.Abs(q) > eps) {
                term *= q;
                res += term;
                n++;
                q = FindQn(n, x);
                if (n > 1e+6) break;
            }

            return res;
            
        }

        public static double CalculateErrFunc(double x, double eps) {
            return 2 / Math.Sqrt(Math.PI) * x * (1 + FindSumOfQn(x, eps));
        }

        public static Polynomial ConstructLagrange(List<List<double>> list) {
            Polynomial result = new Polynomial();
            for (int i = 0; i < list.Count(); i++) {
                Polynomial term = new Polynomial(new Dictionary<int, double> { { 0, 1 } });
                for (int j = 0; j < list.Count(); j++)
                {
                    if (j == i) continue;

                    term *= (new Polynomial(new Dictionary<int, double> { { 1, 1 } }) - list[j][0]) / (list[i][0] - list[j][0]);

                }
                result += term * list[i][1];
            }

            return result;
        }

        public static int FindGCD(int a, int b)
        {

            int firstNum = a < 0 ? Math.Abs(a) : a;
            int secondNum = b < 0 ? Math.Abs(b) : b;

            if (firstNum == 0)
                return secondNum;
            if (secondNum == 0)
                return firstNum;

            // Base case
            if (firstNum == secondNum)
                return firstNum;

            // a is greater
            if (firstNum > secondNum)
                return FindGCD(firstNum - secondNum, secondNum);
            return FindGCD(firstNum, secondNum - firstNum);
        }
    }
}
