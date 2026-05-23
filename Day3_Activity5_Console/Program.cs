using static System.Net.Mime.MediaTypeNames;

namespace Day3_Activity5_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter a Number : ");
            int number = int.Parse(Console.ReadLine());
            PrintMultiplicationTable(10);
        }
        public static void PrintMultiplicationTable(int number)
        {

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine($"{number} x {i} = {number * i}");
            }

            /*static double Add(int a, int b)
            {
                int result = a + b;
                Console.WriteLine(result);
                return result;
            }
            static double Subtract(int a, int b)
            {
                int result = a - b;
                Console.WriteLine(result);
                return result;
            }
            static double Multiply(int a, int b)
            {
                int result = a * b;
                Console.WriteLine(result);
                return result;
            }
            static double Divide(double a, double b)
            {
                double result = a / b;
                Console.WriteLine(result);
                return result;
            }*/

        }


    }
}
