namespace Day4_Activity8_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Greet();
            Greet("Saranjan");
            Greet("Saranjan",5);

        }
        public static void Greet()
        {
            Console.WriteLine("Hello, guest!");

        }
        public static void Greet(string name)
        {
            Console.WriteLine($"Hello, [{name}]!");
        }
        public static void Greet(string name, int times)
        {
            for (int i = 1; i < times; i++)
            {
                Console.WriteLine($"Hello, [{name}]!");
            }
        }
    }
}
