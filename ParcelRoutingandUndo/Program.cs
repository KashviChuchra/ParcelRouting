namespace ParcelRoutingandUndo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var routingSystem = new RoutingSystem();
            Console.WriteLine("Parcel Routing ready. Enter a command, or type EXIT.");


            while (Console.ReadLine() is { } inputLine)
            {
                var parts = inputLine.Split(' ',StringSplitOptions.RemoveEmptyEntries);

                if (parts.Length == 0)
                {
                    continue;
                }
                switch (parts[0].ToUpperInvariant())
                {
                    case "ADD_CENTRE" when parts.Length == 2:
                        Console.WriteLine(routingSystem.AddCentre(parts[1]));
                        break;

                    case "ADD_ROUTE" when parts.Length == 3:
                        Console.WriteLine(routingSystem.AddRoute(parts[1], parts[2]));
                        break;

                    case "FIND_ROUTE" when parts.Length == 3:
                        foreach (string line in routingSystem.FindRoute(parts[1], parts[2]))
                        {
                            Console.WriteLine(line);
                        }
                        break;

                    case "UNDO" when parts.Length == 1:
                        Console.WriteLine(routingSystem.Undo());
                        break;

                    case "EXIT" when parts.Length == 1:
                        return;

                    default:
                        Console.WriteLine("Invalid command.");
                        break;
                }
            }
            Console.WriteLine("Hello, World!");
        }
    }
}


// input: ADD_CENTRE HUB1
// switch -> first word, no of words