namespace ConsoleApp13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("1 -> Fractions\n2 -> Magazine\n> ");

            switch (Console.ReadLine()!)
            {
                case "1":
                    Library.HandleFractions();
                    break;
                case "2":
                    Library.HandleMagazine();
                    break;
            }
        }
    }
}