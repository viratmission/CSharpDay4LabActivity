namespace Day4_Activity4_Consolee
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine(ReverseString("pallvi"));
            Console.WriteLine(IsPalindrome("AmmA"));
            Console.ReadKey();

        }
        public static string ReverseString(string text)
        {

            string reversed = "";
            for (int i = text.Length - 1; i >= 0; i--)
            {
                reversed += text[i];
            }
            return reversed;

        }
        public static bool IsPalindrome(string text)
        {

            string reversed = ReverseString(text);
            return text == reversed;

        }
    }
}

