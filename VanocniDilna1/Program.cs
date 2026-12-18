namespace VanocniDilna1;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
        
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("Veselé Vánoce!\n");

        List<string> _sezanmdarku = new List<string>();
        string darek;
        Console.ForegroundColor = ConsoleColor.DarkBlue;
        Console.WriteLine("Napis jeziskovi co chces k vanocum");
        Console.WriteLine("Pro zkonceni zmacknete ENTER\n");
        Console.ForegroundColor = ConsoleColor.White;
        do
        {
            darek = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(darek))
            {
                _sezanmdarku.Add(darek);
            }
        } while (!string.IsNullOrWhiteSpace(darek));
        
        VypisDarku(_sezanmdarku);
        
        static void VypisDarku(List<string> gifts)
        {
            Console.WriteLine("\n--- Seznam dárků ---");
            
            if (gifts.Count == 0)
            {
                Console.WriteLine("Žádné dárky nebyly zapsány.");
                return;
            }

            for (int i = 0; i < gifts.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {gifts[i]}");
            }
        }
        
        Pocetdarku(_sezanmdarku);

        static void Pocetdarku(List<string> gifts)
        {
            Console.ForegroundColor = ConsoleColor.DarkMagenta;
            Console.WriteLine($"\nCelkový počet dárků: {gifts.Count}");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine("\nStiskněte Enter pro ukončení programu...");
            Console.ReadLine();
        }
       
        




    }
}