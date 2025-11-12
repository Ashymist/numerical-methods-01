using numerical_methods01;
namespace TestFunctions;

public class PolynomialTest
{

    [Fact]
    public void TestConstructors()
    {
        Dictionary<int, double> coefficients = new Dictionary<int, double>();
        coefficients.Add(0, 5);
        coefficients.Add(1, -3);
        coefficients.Add(2, 1);
        coefficients.Add(3, 5);
        coefficients.Add(4, -9.5);
        Polynomial pol1 = new Polynomial(coefficients);
        Assert.Equal(coefficients, pol1.coefficients);
    }

    [Fact]
    public void TestPlus() {
        Dictionary<int, double> coefficients1 = new Dictionary<int, double>();
        coefficients1.Add(0, 5);
        coefficients1.Add(1, -3);
        coefficients1.Add(2, 1);
        coefficients1.Add(3, 5);
        coefficients1.Add(4, -9.5);
        Dictionary<int, double> coefficients2 = new Dictionary<int, double>();
        coefficients2.Add(1, 3);
        coefficients2.Add(2, -7);
        coefficients2.Add(3, 2);
        coefficients2.Add(4, 3.6);
        coefficients2.Add(5, 12);
        coefficients2.Add(6, -1.5);
        Polynomial pol1 = new Polynomial(coefficients1);
        Polynomial pol2 = new Polynomial(coefficients2);
        Polynomial pol3 = pol1 + pol2;
        Assert.Equal(pol3.coefficients, new Dictionary<int, double> { { 0, 5 }, { 1, 0 }, { 2, -6 }, { 3, 7 }, { 4, -5.9 }, { 5, 12 }, { 6, -1.5 } });
    }

    [Fact]
    public void TestMinus() {
        Dictionary<int, double> coefficients1 = new Dictionary<int, double>();
        coefficients1.Add(0, 5);
        coefficients1.Add(1, -3);
        coefficients1.Add(2, 1);
        coefficients1.Add(3, 5);
        coefficients1.Add(4, -9.5);
        Dictionary<int, double> coefficients2 = new Dictionary<int, double>();
        coefficients2.Add(1, 3);
        coefficients2.Add(2, -7);
        coefficients2.Add(3, 2);
        coefficients2.Add(4, 3.6);
        coefficients2.Add(5, 12);
        coefficients2.Add(6, -1.5);
        Polynomial pol1 = new Polynomial(coefficients1);
        Polynomial pol2 = new Polynomial(coefficients2);
        Polynomial pol3 = pol1 - pol2;
        Assert.Equal(pol3.coefficients, new Dictionary<int, double> { { 0, 5 }, { 1, -6 }, { 2, 8 }, { 3, 3 }, { 4, -13.1 }, { 5, -12 }, { 6, 1.5 } });
    }

    [Fact]
    public void TestTimes() {
        Dictionary<int, double> coefficients1 = new Dictionary<int, double>();
        coefficients1.Add(0, -5);
        coefficients1.Add(1, 1);
        Dictionary<int, double> coefficients2 = new Dictionary<int, double>();
        coefficients2.Add(1, 1);
        coefficients2.Add(2, 2);
        coefficients2.Add(3, 1);
        Polynomial pol1 = new Polynomial(coefficients1);
        Polynomial pol2 = new Polynomial(coefficients2);
        Polynomial pol3 = pol1 * pol2;
        Assert.Equal(pol3.coefficients, new Dictionary<int, double> { { 1, -5 }, { 2, -9 }, { 3, -3 }, { 4, 1 }});
    }

    [Fact]
    public void TestPlusNumber() {
        Dictionary<int, double> coefficients = new Dictionary<int, double>();
        coefficients.Add(1, 1);
        coefficients.Add(2, 2);
        coefficients.Add(3, 1);
        Polynomial pol  = new Polynomial(coefficients);
        Polynomial pol3 = pol + 5.3;
        Assert.Equal(pol3.coefficients, new Dictionary<int, double> { {0, 5.3},{1, 1}, {2, 2}, {3, 1} });
    }

    [Fact]
    public void TestMinusNumber()
    {
        Dictionary<int, double> coefficients = new Dictionary<int, double>();
        coefficients.Add(0, 1);
        coefficients.Add(1, 1);
        coefficients.Add(2, 2);
        coefficients.Add(3, 1);
        Polynomial pol = new Polynomial(coefficients);
        Polynomial pol3 = pol - 9;
        Assert.Equal(pol3.coefficients, new Dictionary<int, double> { { 0, -8 }, { 1, 1 }, { 2, 2 }, { 3, 1 } });
    }
    [Fact]
    public void TestDivideByNumber()
    {
        Dictionary<int, double> coefficients = new Dictionary<int, double>();
        coefficients.Add(0, 1);
        coefficients.Add(1, 1);
        coefficients.Add(2, 2);
        coefficients.Add(3, 1);
        Polynomial pol = new Polynomial(coefficients);
        Polynomial pol3 = pol / 9;
        Assert.Equal(pol3.coefficients, new Dictionary<int, double> { { 0, 1.0/9 }, { 1, 1.0/9 }, { 2, 2.0/9 }, { 3, 1.0/9 } });
    }

    [Fact]
    public void TestTimesNumber() {
        Dictionary<int, double> coefficients = new Dictionary<int, double>();
        coefficients.Add(0, 1);
        coefficients.Add(1, -3);
        coefficients.Add(2, 2);
        coefficients.Add(3, 0.5);
        Polynomial pol = new Polynomial(coefficients);
        Polynomial pol3 = pol * 9;
        Assert.Equal(pol3.coefficients, new Dictionary<int, double> { { 0, 9 }, { 1, -27 }, { 2, 18 }, { 3, 4.5 } });
    }

    [Fact]
    public void TestCalculate() {
        Dictionary<int, double> coefficients = new Dictionary<int, double>();
        coefficients.Add(0, 1);
        coefficients.Add(1, 2);
        coefficients.Add(2, 2);
        coefficients.Add(3, 0.5);
        Polynomial pol = new Polynomial(coefficients);
        double result = pol.Calculate(4);
        Assert.Equal(73,result);

    }
}
