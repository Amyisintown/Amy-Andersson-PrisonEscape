Console.Clear();

Console.WriteLine(@"Welcome to Prison escape! 👽 ALIEN INVASION EDITION 👽
---------------------------------------------------------------------
 
You wake up inside a prison cell inside an alien spaceship.

You've heard rumors about aliens kidnapping people and probing them.

You need to find the items to help you escape before you suffer the same fate.

Press ENTER to continue");

// Jag kom nyss på att man kunde lägga in emojis :)
// Jag älskar South Park o ville göra samma koncept som första avsnittet ^^
//jag testade att lägga in "Press ENTER to continue", egentligen kan man bara trycka på vad som helst men jag tycker det ser lite stiligare ut.

Console.ReadLine();
Console.Clear();

// Föremål som man inte har i början men kan hitta^^
bool blipp = false;
bool skiftnyckel = false;
bool pistol = false;
bool alienUniform = false;

int tittar = 0;

// Gör så att spelaren kan avsluta sökningen själv
bool avslutaSokning = false;

while (tittar < 3 && !avslutaSokning)
// 3 för att man kan hitta max 3 vanliga föremål.
// Man kan också välja att be eller avsluta sökningen.

{
    Console.WriteLine(@"Where do you want to search?
---------------------------------------------------------------------
1. Under the strange looking alien bed

2. Inside the living toilet's mouth

3. Behind the laserbeam console

4. Don't search, pray

5. Stop searching

---------------------------------------------------------------------
Enter your choice:");

    string val = Console.ReadLine() ?? "";

    Console.Clear();

    if (val == "1" && !blipp) // Find the contactless payment card
    {
        blipp = true;
        tittar++;
        Console.WriteLine("You found a contactless payment card, maybe you could pay your way out");
    }

    else if (val == "2" && !skiftnyckel) // Hitta alien skiftnyckeln
    {
        skiftnyckel = true;
        tittar++;

        Console.WriteLine("You found a strange, and weirdly mushy, alien tool");
    }

    else if (val == "3" && !pistol) // Hitta den klibbiga pistolen
    {
        pistol = true;
        tittar++;

        Console.WriteLine("Gross! You found a gun that looks suspiciously like a probe!");
    }

    else if (val == "4") // Tyckte det var roligt att lägga till att man kunde be
    {
        if (!alienUniform)
        {
            alienUniform = true;
            Console.WriteLine("Your prayers are paying off! An alien halloween costume falls from the sky!");
        }
        else
        {
            Console.WriteLine("You already have an alien costume. Maybe try praying for something else!");
        }

        avslutaSokning = true;
    }

    else if (val == "5") // Gör att man kan avsluta searchen tidigt
    {
        Console.WriteLine("You stopped your search, time to find a way to escape!");
        avslutaSokning = true;
    }

    else
    {
        Console.WriteLine("Dude, you gotta look elsewhere, time is running out");
    }

    // Gör så att spelaren hinner läsa vad den hittat
    Console.WriteLine("\nPress ENTER to continue...");
    Console.ReadLine();

    Console.Clear();
}

// Här avslutas sökningen automatiskt när man hittat 3 föremål.

// INVENTORY

Console.WriteLine(@"Your items:
---------------------------------------------------------------------");

if (blipp)
{
    Console.WriteLine("Contactless payment card\n");
}

if (skiftnyckel)
{
    Console.WriteLine("Alien powertool\n");
}

if (pistol)
{
    Console.WriteLine("Weirdly sticky space pistol\n");
}

if (alienUniform)
{
    Console.WriteLine("Alien Halloween costume\n");
}

// Visar sakerna om man har dem, annars visar det inte upp dem.
// La till en extra kontroll om man inte har hittat någonting.

if (!blipp && !skiftnyckel && !pistol && !alienUniform)
{
    Console.WriteLine("Your pockets are empty. Good luck...");
}

Console.WriteLine("---------------------------------------------------------------------");
Console.WriteLine("\nPress ENTER to continue escaping");

Console.ReadLine();
Console.Clear();

// LITE ESCAPE ROUTES!

Console.WriteLine(@"You gotta find a way out! Choose an escape route!
---------------------------------------------------------------------
1. The console next to the laser beams

2. The weird toilet that might be alive

3. Crawl through the airvent

4. Escape through the window

");
//Jag ville inte ha laundry exit, passade inte riktigt temat. Jag hoppas att det e lugnt att jag kör ett annat tema istället. Jag vet inte riktigt om aliens tvättar sina kläder.
string rutt = Console.ReadLine() ?? "";

Console.Clear();

switch (rutt)
{
    case "1":
        Console.WriteLine("You approach the laserbeam console.");

        if (blipp && skiftnyckel)
        {
            Console.WriteLine("\nYou use the payment card and alien tool to hack the console. It cost 10 dollars to open the door, weirdly enough.");
            Console.WriteLine("\nThe laser beams turn off!");
            Console.WriteLine("\nYOU ESCAPED SUCCESSFULLY, YOU'RE FREE!");
        }
        else
        {
            Console.WriteLine("\nYou are missing an important item!");
            Console.WriteLine("\nThe laser beams activate. YOU GOT FRIED TO DEATH!");
        }
        break;
        //jag glömde break här, det blev väldigt jobbigt o stoppa terminalen ._.

    case "2":
        Console.WriteLine("You approach the weird living toilet.");

        if (pistol)
        {
            Console.WriteLine("\nYou threaten the living toilet with your space pistol.");
            Console.WriteLine("\nIt opens a secret passage!");
            Console.WriteLine("\nYOU SUCCESSFULLY RETURN TO EARTH... IN A VERY GROSS WAY");
        }
        else
        {
            Console.WriteLine("\nThe toilet eats you alive!");
            Console.WriteLine("\nYOU DIED IN A VERY GROSS WAY!");
        }
        break;

    case "3":
        Console.WriteLine("You crawl towards the airvent.");

        if (skiftnyckel)
        {
            Console.WriteLine("\nYou use the alien tool to open the airvent.");
            Console.WriteLine("\nYou crawl through and escape!");
            Console.WriteLine("\nYOU ESCAPED SUCCESSFULLY!");
        }
        else
        {
            Console.WriteLine("\nYou cannot open the airvent!");
            Console.WriteLine("\nTHE ALIENS CAME BACK, YOU GOT PROBED!");
        }
        break;

    case "4":
        Console.WriteLine("You try to escape through the window.");

        if (!alienUniform)
        {
            Console.WriteLine("\nThe aliens recognize you!");
            Console.WriteLine("\nYOU GOT PROBED!");
        }
        else
        {
            Console.WriteLine("\nYou are wearing the alien uniform.");
            Console.WriteLine("\nDo you want to walk or run?");
            Console.WriteLine("\nWrite walk or run:");

            string action = (Console.ReadLine() ?? "").ToLower();
            //jag behövde lägga till ToLower för att den ska läsa riktigt...

            Console.Clear();

            if (action == "walk")
            {
                Console.WriteLine("\nYou calmly walk past the aliens.");
                Console.WriteLine("\nYOU ESCAPED SUCCESSFULLY!");
            }
            else if (action == "run")
            {
                Console.WriteLine("\nThe aliens notice you running!");
                Console.WriteLine("\nYOU GOT PROBED!");
            }
            else
            {
                Console.WriteLine("Invalid action!");
                Console.WriteLine("\nYOU DIED OF EMBARASSMENT!");
            }
        }
        break;

    // Jag råkade glömma break här tidigare och det blev problem 😵‍💫

    default:
        Console.WriteLine("Invalid choice!");
        Console.WriteLine("\nYOU STOOD THERE CONFUSED WHILE THE ALIENS PROBED YOU!");
        break;
}
//jag la till /n för att det ska bli lite finare rader. Tror spelet fungerar likadant med det.
// GAME OVER

Console.WriteLine(@"
                       .-.
        .-''`''-.    |(@ @)
     _/`oOoOoOoOo`\_ \ \-/
    '.-=-=-=-=-=-=-.' \/ \
      `-=.=-.-=.=-'    \ /\
         ^  ^  ^       _H_ \

---------------------------------------------------------------------
                         GAME OVER!
---------------------------------------------------------------------");
//lite stilig "GAME OVER!" Jag googlade lite om andra terminalspel för att få lite visuella exempel :)

Console.ReadLine();
