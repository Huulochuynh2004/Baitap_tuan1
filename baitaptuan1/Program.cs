using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace baitaptuan1
{       
    class LinearEquationSolver
    {
        protected double a, b;

        public LinearEquationSolver(double a, double b)
        {
            this.a = a;
            this.b = b;
        }

        public virtual void Solve()
        {
            if (a == 0)
            {
                if (b == 0)
                    Console.WriteLine("Phương trình có vô số nghiệm.");
                else
                    Console.WriteLine("Phương trình vô nghiệm.");
            }
            else
            {
                double x = -b / a;
                Console.WriteLine($"Nghiệm của phương trình là x = {x}");
            }
        }
    }

    class QuadraticEquationSolver : LinearEquationSolver
    {
        private double c;

        public QuadraticEquationSolver(double a, double b, double c) : base(a, b)
        {
            this.c = c;
        }

        public override void Solve()
        {
            if (a == 0)
            {
                LinearEquationSolver linear = new LinearEquationSolver(b, c);
                linear.Solve();
                return;
            }

            double delta = b * b - 4 * a * c;
            if (delta < 0)
            {
                Console.WriteLine("Phương trình vô nghiệm thực.");
            }
            else if (delta == 0)
            {
                double x = -b / (2 * a);
                Console.WriteLine($"Phương trình có nghiệm kép: x = {x}");
            }
            else
            {
                double sqrtDelta = Math.Sqrt(delta);
                double x1 = (-b + sqrtDelta) / (2 * a);
                double x2 = (-b - sqrtDelta) / (2 * a);
                Console.WriteLine($"Phương trình có hai nghiệm phân biệt: x1 = {x1}, x2 = {x2}");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine("Giải phương trình bậc hai: ax^2 + bx + c = 0");
            Console.Write("Nhập a: ");
            double a = double.Parse(Console.ReadLine());
            Console.Write("Nhập b: ");
            double b = double.Parse(Console.ReadLine());
            Console.Write("Nhập c: ");
            double c = double.Parse(Console.ReadLine());

            QuadraticEquationSolver solver = new QuadraticEquationSolver(a, b, c);
            solver.Solve();

            Console.WriteLine("Nhấn phím bất kỳ để thoát...");
            Console.ReadKey();
        }
    }
}
