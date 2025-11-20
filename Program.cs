namespace Legg_sammen_2_tall
{
    internal class Program
    {
        // Gjøres statiske 
        static int TallEn = 5;
        static int TallTo = 10;

        // Gjøres statisk slik at Main kan kalle den direkte
        public static int LeggSammenToTall(int first, int first2)
        {
            return first + first2;
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
            
            Console.WriteLine($"Total er: {LeggSammenToTall(TallEn, TallTo)}");
        }
    }
}
