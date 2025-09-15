string input;


Random rand = new Random();

int number = rand.Next(36);


Console.WriteLine("Vill du betta på ett nummer eller en färg?");

input = Console.ReadLine();

if (input == "nummer" || input == "Nummer")
{
    Console.WriteLine("Skriv ett nummer mellan 1 och 36");
}

if (input == "färg" || input == "Färg")
{
    Console.WriteLine("Svart eller rött?");
}

for (int i = 0; i <= number; i++)
{
    if (i == 0)
        {
        Console.ForegroundColor = ConsoleColor.Green;
        }
    else if (i % 2 == 0)
        {
            Console.ForegroundColor = ConsoleColor.Gray;
        }
    else if (i % 2 == 1)
    {
        Console.ForegroundColor= ConsoleColor.Red;
    }
        Console.WriteLine(i);
}