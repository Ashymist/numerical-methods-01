namespace numerical_methods01
{
    internal class Program
    {
        static void Main()
        {


            Args args = GetParameters();
            List<List<double>> table = TableHelper.CalculateErrFuncTable(args.leftBorder, args.rightBorder, args.step, args.epsilon);
            OutputHelper.PrintErrFuncTable(table);


            Polynomial lagrange = MathFunctions.ConstructLagrange(table);
            List<List<double>> errTable = TableHelper.CalculateValueErrorsTable(args.leftBorder, args.rightBorder, args.step, args.epsilon, lagrange);

            OutputHelper.PrintErrorDeltaCloseToZero(errTable);

            double maxError = TableHelper.FindMaxValueInTable(errTable);
            Console.WriteLine($"Max error= {maxError}");

        }

        

        public static Args GetParameters() {
            OutputHelper.PrintDivider(" ENTER PARAMETERS ");
            Console.Write("a = ");
            double.TryParse(Console.ReadLine(), out double a);
            Console.Write("b = ");
            double.TryParse(Console.ReadLine(), out double b);
            Console.Write("h = ");
            double.TryParse(Console.ReadLine(), out double h);
            Console.Write("eps = ");
            double.TryParse(Console.ReadLine(), out double eps);
            OutputHelper.PrintDivider();
            return new Args(a, b, h, eps);
        }
        
    }
}
