using numerical_methods01;

namespace TestFunctions
{
    public class MathFunctionsTest
    {
        const int digitsOfPrecision = 10;

        [Fact]
        public void TestFindQ()
        {
            Assert.Equal(
                Math.Round(-1.0/75,digitsOfPrecision),
                Math.Round(MathFunctions.FindQn(0,0.2),digitsOfPrecision)
                );
            Assert.Equal(
                Math.Round(-3.0 / 250, digitsOfPrecision),
                Math.Round(MathFunctions.FindQn(1, 0.2), digitsOfPrecision)
                );
            Assert.Equal(
                Math.Round(-1.0 / 105, digitsOfPrecision),
                Math.Round(MathFunctions.FindQn(2, 0.2), digitsOfPrecision)
                );
        }
        
        [Fact]
        public void TestSumOfQn() {
            Assert.Equal(
                Math.Round(-1.0 / 75 + (-1.0 / 75) * (-3.0 / 250), digitsOfPrecision),
                Math.Round(MathFunctions.FindSumOfQn(0.2, 0.01), digitsOfPrecision)
                );
        }

        [Fact]
        public void TestCalculateErrFunc() {
            Assert.Equal(
                Math.Round(2/Math.Sqrt(Math.PI)*0.2*(1 -1.0 / 75 + (-1.0 / 75) * (-3.0 / 250)), digitsOfPrecision),
                Math.Round(MathFunctions.CalculateErrFunc(0.2,0.01), digitsOfPrecision)
                );
            
        }
        
    }
}