using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace numerical_methods01
{
    public static class TableHelper
    {
        public static List<List<double>> CalculateErrFuncTable(double leftBorder, double rightBorder, double step, double epsilon)
        {
            List<List<double>> table = new List<List<double>>();


            for (double i = leftBorder; i <= rightBorder; i += step)
            {
                table.Add(new List<double> { i, MathFunctions.CalculateErrFunc(i, epsilon) });
            }

            return table;
        }

        public static List<List<double>> CalculateValueErrorsTable(double leftBorder, double rightBorder, double step, double epsilon, Polynomial lagrange) {
            List<List<double>> errTable = new List<List<double>>();
            for (double i = leftBorder; i <= rightBorder; i += step / 10)
            {
                errTable.Add(new List<double> { i, Math.Abs(MathFunctions.CalculateErrFunc(i, epsilon) - lagrange.Calculate(i)) });

            }
            return errTable;
        }

        public static double FindMaxValueInTable(List<List<double>> table) {
            double max = 0;

            foreach (var pair in table)
            {
                if (pair[1] > max) max = pair[1];
            }
            return max;
        }
    }
}
