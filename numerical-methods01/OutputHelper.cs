using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace numerical_methods01
{
    public static class OutputHelper
    {
        const int dividerLength = 70;

        public static void PrintErrFuncTable(List<List<double>> table) {
            PrintDivider(" ERROR FUNCTION VALUE TABLE ");
            for (int i = 0; i < table.Count; i++)
            {
                Console.Write($"x={Math.Round(table[i][0], 15)}\terf({Math.Round(table[i][0], 15)})= \t{Math.Round(table[i][1], 15)}");

                Console.WriteLine();
            }
            PrintDivider();
        }

        public static void PrintErrorDeltaCloseToZero(List<List<double>> table)
        {
            PrintDivider(" X WHERE ERROR DELTA EQUALS 0 ");
            double tolerance = 1e-8;
            foreach(var pair in table) {
                if (pair[1]<tolerance) Console.WriteLine($"x={Math.Round(pair[0],3)}\tdelta=0");
            }
            PrintDivider();
        }
        
        public static void PrintDivider(string text) {
            Console.WriteLine(new string('=', (dividerLength - text.Length) / 2) + text + new string('=', (dividerLength - text.Length) / 2));
        }
        public static void PrintDivider() {
            Console.WriteLine(new string('=', dividerLength));
        }
    }
}
