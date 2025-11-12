using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace numerical_methods01
{
    public class Fraction
    {
        public int Numerator { get; set; }
        public int Denominator { get; set; }
        public double DoubleValue => (double)Numerator / Denominator;

        public Fraction(int numerator, int denominator) {
            int gcd = MathFunctions.FindGCD(numerator, denominator);
            Numerator = numerator / gcd;
            Denominator = denominator / gcd;
        }

        public Fraction(double value) {
            string numnStr = value.ToString();
            int numberOfDigits = numnStr.Length - numnStr.IndexOf('.') - 1;

            int numerator = (int)(value * Math.Pow(10, numberOfDigits));
            int denominator = (int)Math.Pow(10, numberOfDigits);

            int gcd = MathFunctions.FindGCD(numerator, denominator);

            Numerator = numerator / gcd;
            Denominator = denominator / gcd;
        }
    }
}
