
using System.Data;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;

// Variabler som ska sparas

int ekonomi = 100;
bool isTrue = false;

// regler
Console.WriteLine("Välkommen till Roulette");
Console.WriteLine("Du kommer kunna betta på en färg eller ett nummer");
Console.WriteLine();
Console.Write("Ifall du bettar på till exempel ");
Console.ForegroundColor = ConsoleColor.Red;
Console.Write("Röd ");
Console.ForegroundColor= ConsoleColor.White;
Console.WriteLine("och vinner, dubblar du din insats.");
Console.WriteLine("Ifall du bettar på ett nummer och vinner, vinner du 36x din insats.");
Console.WriteLine();


// while loop som gör det möjligt att spela igen

while (!isTrue)
{

// Några variabler

    string svar;

    Random rand = new Random();

    List<int> list = new List<int>();
    List<string> list2 = new List<string>();
    List<string> list3 = new List<string>();

    int number = rand.Next(36);
    string input;

    int insats = 0;
    
    string insatsText;

    int satsningsNummer;
    string satsningsNummerText;
    bool felNummer = false;
    bool felFärg = false;
    bool felOrd = false;

//Början av spelet
    
    Console.WriteLine("Du har " + ekonomi + " kr just nu");
    while (!felOrd)
    {
        Console.WriteLine("Vill du betta på ett nummer eller en färg?");
        input = Console.ReadLine();
        list3.Add(input);
        if (input == "Nummer" || input == "nummer" || input == "Färg" || input == "färg")
        {
            felOrd = true;
        }
        else
        {
            Console.Clear();
            Console.WriteLine("Du kan bara betta på ett nummer eller en färg");
            list3.Clear();
        }
    }
    
    

    
    Console.Clear();
    Console.WriteLine("Du har " + ekonomi + " kr just nu");

    // if satser beroende på vad man vill betta på
        if (list3[0] == "nummer" || list3[0] == "Nummer")
        {   
        
            while (!felNummer)
            {
                Console.WriteLine("Skriv hur mycket du vill satsa");
                insatsText = Console.ReadLine();
                insats = Convert.ToInt32(insatsText);

            


            if (ekonomi < insats)
                {
                    Console.WriteLine("Du har tyvärr inte så mycket pengar");
                }
                else
                {
                    felNummer = true;
                }
            }
            Console.WriteLine("Vilket nummer vill du satsa på, 1 - 36");
            ekonomi = ekonomi - insats;
            satsningsNummerText = Console.ReadLine();
            satsningsNummer = Convert.ToInt32(satsningsNummerText);
            list.Add(satsningsNummer);
        }
        else
        {
            list.Add(1);
        }


        if (list3[0] == "färg" || list3[0] == "Färg")
        {
            while (!felNummer)
            {
            while (!felFärg)
            {
                Console.WriteLine("Svart eller röd?");
                satsningsNummerText = Console.ReadLine();
                list2.Add(satsningsNummerText);
                if (list2[0] == "Svart" || list2[0] == "svart" || list2[0] == "Röd" || list2[0] == "röd")
                {
                     felFärg = true;
                }
                else
                {
                    Console.Clear();
                    Console.WriteLine("Du måste skriva Svart eller Röd");
                    list2.Clear();
                }
            }
                
                Console.Clear();
                Console.WriteLine("Du har " + ekonomi + " kr just nu");
                Console.WriteLine("Skriv hur mycket du vill satsa");
                insatsText = Console.ReadLine();
                insats = Convert.ToInt32(insatsText);

                if (insats < 1)
                {
                Console.WriteLine("Du kan inte betta mindre än 1kr");
                }
                else if (ekonomi < insats)
                {
                    Console.WriteLine("Du har tyvärr inte så mycket pengar");
                }
                else
                {
                    felNummer = true;
                }
            }
            ekonomi = ekonomi - insats;
        }
        else
        {
            list2.Add("hej");
        }
    
    Console.Clear();
    

    // for loopen som skriver ut alla nummer

    for (int i = 0; i <= number; i++)
    {
        if (i % 2 == 0)
        {
            Console.ForegroundColor = ConsoleColor.White;
        }
        if (i % 2 == 1)
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }

        Console.WriteLine(i);
        
    }
// Skriver ut vinnande nummer

    Console.ForegroundColor = ConsoleColor.White;
    Console.WriteLine();
    Console.Write("Det vinnande nummret blev ");
    Console.ForegroundColor = ConsoleColor.Yellow;
    Console.WriteLine(number + "!");
    Console.ForegroundColor = ConsoleColor.White;

// Skriver ut hur mycket du vann

    if (number % 2 == 0 && (list2[0] == "Svart" || list2[0] == "svart"))
    {
        list2.RemoveAt(0);
        Console.WriteLine("Du vann " + (insats * 2) + " kr");
        ekonomi = ekonomi + (insats * 2);
    } 
    if (number % 2 == 1 && (list2[0] == "Röd" || list2[0] == "röd"))
    {
        list2.RemoveAt(0);
        Console.WriteLine("Du vann " + (insats * 2) + " kr");
        ekonomi = ekonomi + (insats * 2);
    } 

    if (list[0] == number)
        {
        list.Remove(0);
        Console.WriteLine("Du vann ");
            Console.WriteLine(insats * 36);
        ekonomi = ekonomi + (insats * 36);
        }
    
        list.Remove(0);
        list2.Remove("hej");

// Ifall din ekonomi går till 0 eller mindre

    if (ekonomi <= 0)
    {
        Console.WriteLine("Du har tyvärr inga pengar kvar");
        break;
    }
    Console.WriteLine();
    Console.WriteLine("Du har " + ekonomi + " kr just nu");
    Console.WriteLine();
    Console.WriteLine("Vill du spela igen?");
    svar = Console.ReadLine();

        if(svar == "Ja" || svar == "ja")
        {
            isTrue = false;
        Console.Clear();
        Console.WriteLine("Du har " + ekonomi + " kr just nu");
    }
        else
        {
            Console.WriteLine("Din slutgiltliga summa blev " + ekonomi + " kr");
        break;
        }
    Console.Clear();
}