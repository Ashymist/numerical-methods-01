using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace numerical_methods01
{
    public class Polynomial
    {
        public Dictionary<int, double> coefficients { get; private set; }

        public Polynomial(Dictionary<int, double> coefficients) => this.coefficients = coefficients;
        
        public Polynomial() => this.coefficients = new Dictionary<int, double>();

        public double Calculate(double x) {
            double result = 0;
            foreach (var pair in coefficients) {
                result += pair.Value * Math.Pow(x,pair.Key);
            }
            return result;
        }

        public static Polynomial operator +(Polynomial left, Polynomial right) {
            Polynomial result = new Polynomial(left.coefficients);
            foreach (var pairOther in right.coefficients)
            {
                if (left.coefficients.TryGetValue(pairOther.Key, out _))
                {
                    result.coefficients[pairOther.Key] = left.coefficients[pairOther.Key] + pairOther.Value;
                }
                else
                {
                    result.coefficients[pairOther.Key] = pairOther.Value;
                }
            }
            return result;
        }

        public static Polynomial operator +(Polynomial left, double right)
        {
            Polynomial result = new Polynomial(left.coefficients);
            if (left.coefficients.TryGetValue(0, out _))
            {
                result.coefficients[0] = left.coefficients[0] + right;
            }
            else
            {
                result.coefficients[0] = right;
            }

            return result;
        }

        public static Polynomial operator -(Polynomial left, Polynomial right)
        {
            Polynomial result = new Polynomial(left.coefficients);
            foreach (var pairOther in right.coefficients)
            {
                if (left.coefficients.TryGetValue(pairOther.Key, out _))
                {
                    result.coefficients[pairOther.Key] = left.coefficients[pairOther.Key] - pairOther.Value;
                }
                else
                {
                    result.coefficients[pairOther.Key] = -pairOther.Value;
                }
            }
            return result;
        }

        public static Polynomial operator -(Polynomial left, double right)
        {
            Polynomial result = new Polynomial(left.coefficients);
                if (left.coefficients.TryGetValue(0, out _))
                {
                    result.coefficients[0] = left.coefficients[0] - right;
                }
                else
                {
                    result.coefficients[0] = -right;
                }
            
            return result;
        }

        public static Polynomial operator *(Polynomial left, Polynomial right) {
            Polynomial result = new Polynomial();
            foreach (var rightPair in right.coefficients) {
                foreach (var leftPair in left.coefficients) {
                    result += new Polynomial(new Dictionary<int, double> { 
                        {
                            leftPair.Key + rightPair.Key,
                            leftPair.Value * rightPair.Value
                        }
                    });
                }
            }
            return result;
        }

        public static Polynomial operator *(Polynomial left, double right) {
            Polynomial result = new Polynomial(left.coefficients);
            foreach (var pair in left.coefficients) {
                result.coefficients[pair.Key] *= right;
            }
            return result;
        }

        public static Polynomial operator /(Polynomial left, double right) {
            if (right == 0) throw new ArgumentException("Right operand can't be 0");
            Polynomial result = new Polynomial(left.coefficients);
            foreach (var pair in left.coefficients) {
                result.coefficients[pair.Key] /= right;
            }
            return result;
        }

    }
}
