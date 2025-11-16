using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace triangleAreaUsingMethod
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Треугольник равносторонний? Да или Нет");
            string answer = Console.ReadLine();
            {
                if (answer == "Да")
                {
                    Operation.SEquilateral(); // Метод Треугольник равносторонний
                }
                else
                {
                    Operation.Square(); // Метод Треугольник неравностороний
                }
            }
        }
        internal class Operation
        {
            public static double Square() //метод Герона для Неравносторонего треугольника
            {
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.WriteLine("Введи длину стороны А");
                double a = int.Parse(Console.ReadLine());
                Console.WriteLine("Введи длину стороны B");
                double b = int.Parse(Console.ReadLine());
                Console.WriteLine("Введи длину стороны C");
                double c = int.Parse(Console.ReadLine());
                // проверяем треугольник ли по методу Check
                Operation.Check(a, b, c);
                // проверяем тип треугольника по методу Checktwo
                Operation.Checktwo(a, b, c);
                //для формулы Герона находим полупериметр
                double semiperimeter = (a + b + c) / 2;
                //расчет по формуле Герона
                double squareNR = Math.Sqrt(semiperimeter * (semiperimeter - a) * (semiperimeter - b) * (semiperimeter - c));
                Console.WriteLine($"\nПлощадь треугольника со сторонами {a}, {b}, {c} = {squareNR}");
                return squareNR;
            }
            /// <summary>
            /// проверяем наличие треугольника
            /// если сумма любых двух сторон больше третий <returns>true (ок), false если нет</returns>
            private static bool Check(double a, double b, double c)
            {
                if (a + b <= c || a + c <= b || b + c <= a) ;
                return false;
                return true;

            }
            /// <summary>
            /// проверяем равносторонний ли треугольник
            /// Если треугольник равносторонний то применяться должен метод Sequilateral
            /// </summary>
            /// <returns></returns>
            private static bool Checktwo(double a, double b, double c)
            {
                if (a == b && a == c)
                {
                    Console.WriteLine("Треугольник равносторонний");
                    Operation.SEquilateral();
                }
                else
                {
                    Console.WriteLine("Все хорошо выполняем расчет для неравностороннего треугольника");

                }
                return false;
                return true;
            }
            public static double SEquilateral() //метод Герона для Равносторонего треугольника
            {
                Console.WriteLine("Введите периметр");
                double perimeter = double.Parse(Console.ReadLine());
                double side = perimeter / 3;
                double semiperimeter = perimeter / 2;
                double squareR = Math.Sqrt(semiperimeter * (semiperimeter - side) * (semiperimeter - side) * (semiperimeter - side));
                Console.WriteLine($"\nПлощадь равносторонненого треугольника  = {squareR}");
                return squareR;
            }
        }
    }
}
