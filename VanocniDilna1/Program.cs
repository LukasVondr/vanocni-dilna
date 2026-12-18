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
        Console.ForegroundColor = ConsoleColor.Green;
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


    }
}