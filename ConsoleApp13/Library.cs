using System.Text.Json;

namespace ConsoleApp13
{
    public class Fraction
    {
        public int Numerator { get; set; }
        public int Denominator { get; set; }
        public Fraction(int numerator, int denominator)
        {
            Numerator = numerator;
            Denominator = denominator;
        }
        public override string ToString()
        {
            return $"{Numerator}/{Denominator}";
        }
    }
    public class Magazine
    {
        public string? Name { get; set; }
        public string? Publisher { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int Pages { get; set; }
        public override string ToString()
        {
            return $"Title: {Name}, Publisher: {Publisher}, Release date: {ReleaseDate.ToShortDateString()}, Number of pages: {Pages}";
        }
    }
    public static class Library
    {
        public static void HandleFractions()
        {
            List<Fraction> fractions = new List<Fraction>();

            Console.Write("\nEnter num of fractions: ");
            int fractionCount = int.Parse(Console.ReadLine()!);
            Console.WriteLine();

            for (int i = 0; i < fractionCount; i++)
            {
                Console.Write($"Fraction {i + 1} - numerator: ");
                int num = int.Parse(Console.ReadLine()!);
                Console.Write($"Fraction {i + 1} - denominator: ");
                int denom = int.Parse(Console.ReadLine()!);
                fractions.Add(new Fraction(num, denom));
                Console.WriteLine();
            }

            string filePath = "fractions.json";
            string json = JsonSerializer.Serialize(fractions, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
            Console.WriteLine("Array of fractions saved to file");
            Console.WriteLine();

            string loadedJson = File.ReadAllText(filePath);
            List<Fraction> loadedFractions = JsonSerializer.Deserialize<List<Fraction>>(loadedJson)!;
            Console.WriteLine("Loaded array of fractions:");
            foreach (var frac in loadedFractions)
            {
                Console.WriteLine(frac);
            }
        }
        public static void HandleMagazine()
        {
            Magazine magazine = new Magazine();

            Console.Write("\nMagazine title: ");
            magazine.Name = Console.ReadLine();
            Console.Write("Publisher: ");
            magazine.Publisher = Console.ReadLine();
            Console.Write("Release date (yyyy-mm-dd): ");
            magazine.ReleaseDate = DateTime.Parse(Console.ReadLine()!);
            Console.Write("Number of pages: ");
            magazine.Pages = int.Parse(Console.ReadLine()!);
            Console.WriteLine();

            string filePath = "magazine.json";
            string json = JsonSerializer.Serialize(magazine, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
            Console.WriteLine("Magazine saved to file");
            Console.WriteLine();

            string loadedJson = File.ReadAllText(filePath);
            Magazine loadedMag = JsonSerializer.Deserialize<Magazine>(loadedJson)!;
            Console.WriteLine("Loaded magazine information:");
            Console.WriteLine(loadedMag);
        }
    }
}