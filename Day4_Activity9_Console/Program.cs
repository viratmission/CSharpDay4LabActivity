namespace Day4_Activity9_Console_
{
     class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            Console.WriteLine(Validator.IsPositive(5));
            Console.WriteLine(Validator.IsInRange(5,2,10));
            Console.WriteLine(Validator.IsPasswordValid("Saran"));
        }

    }
    public static class Validator
    {
        public static bool IsPositive(double number)
        {
            return number > 0;
            
        }
        public static bool IsInRange(int number, int min, int max)
        {
            return number > min && number < max;
        }
        public static bool IsPasswordValid(string password)
        {
                return password.Length>=8;
        }
    }
}
