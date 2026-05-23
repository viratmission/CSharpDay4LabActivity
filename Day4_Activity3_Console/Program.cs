namespace Day4_Activity3_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Add(10,2);
            Subtract(10,2);
            Multiply(10,2);
            Divide(10,2);
        }
        static void Add(int a, int b)
        {
            int result=a + b;
            Console.WriteLine(result); 
           
        }
        static  void Subtract(int a, int b)
        {
            int result = a - b;
            Console.WriteLine(result);
           
        }
        static void Multiply(int a, int b)
        {
            int result = a * b;
            Console.WriteLine(result);
            
        }
        static void Divide(double a, double b)
        {
            double result = a / b;
            Console.WriteLine(result);
           
        }
    }
}
