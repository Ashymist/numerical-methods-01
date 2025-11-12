using numerical_methods01;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestFunctions
{
    public class FractionTest
    {
        [Fact]
        public void TestConstructor() {
            Fraction fraction = new Fraction(12,6);
            Assert.Equal(2,fraction.Numerator);
            Assert.Equal(1,fraction.Denominator);

            Fraction fraction2 = new Fraction(3, 4);
            Assert.Equal(3, fraction2.Numerator);
            Assert.Equal(4, fraction2.Denominator);

            Fraction fraction3 = new Fraction(4, 6);
            Assert.Equal(2, fraction3.Numerator);
            Assert.Equal(3, fraction3.Denominator);

            Fraction fraction4 = new Fraction(-2, 6);
            Assert.Equal(-1, fraction4.Numerator);
            Assert.Equal(3, fraction4.Denominator);

            Fraction fraction5 = new Fraction(0.5);
            Assert.Equal(1, fraction5.Numerator);
            Assert.Equal(2, fraction5.Denominator);
        }
    }
}
