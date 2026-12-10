using System;

namespace NestedFormula
{
    internal static class Program
    {
        private static double EEvaluateMultiply(int depth, int r)
        {
            var x = r * depth + 1.0;          // 最内层的 2N+1
            for (var k = depth - 1; k >= 0; k--)
            {
                x = (r * k + 1.0) + x / (k + 1.0);
            }
            return x;
        }

        private static double HalfPiEvaluateMultiply(int depth, double r = 1.0)
        {
            var x = r + depth / ((2 * depth + 1.0));
            for (int k = depth - 1; k >= 1; k--)
            {
                x = r + k / ((2 * k + 1.0)) * x;
            }
            return x;
        }
        private const double Gamma = 0.5772156649;

        private static void Main(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("用法示例：NestedFormula.exe 30   （不传参数默认 N=100）");
            }
            var x = Math.Pow(Math.PI, Math.E);
            var y = 2.0 * HalfPiEvaluateMultiply(100, Math.Pow(Math.PI, Math.E - 1));
            Console.WriteLine($"π^e = {x:R}");
            Console.WriteLine($"2 * (r + 1/3*(r + 2/5*(1 + 3/7*(r + ...)))) = {y:R}");

            var depth = 100;
            if (args.Length > 0 && int.TryParse(args[0], out var parsed))
            {
                depth = parsed;
            }
            for (int r = 0; r < 10; r++)
            {
                Console.WriteLine($"截断深度 N = {depth}");
                Console.WriteLine($"乘法解释   1 + 1/1*(r+1 + 1/2*(2r+1 + ...))      = {EEvaluateMultiply(depth, r):R}");
                Console.WriteLine($"参考值     {r + 1}e                               = {(r + 1) * Math.E:R}");
                Console.WriteLine();
            }
        }
    }

}