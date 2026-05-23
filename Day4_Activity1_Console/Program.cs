using System.Xml.Linq;

namespace Day4_Activity1_Console
{
    internal class Program
    {
        static void Main(string[] args)
        {
            SayHello();//Activity 1
            GreetUser("Saranjan");//Activity 2
        }
        static void SayHello()
        {
            Console.WriteLine("Hello, World!");
        }
        static void GreetUser(string name)
        {
            Console.WriteLine($"Hello, [{name}]!");
        }
    }
}
