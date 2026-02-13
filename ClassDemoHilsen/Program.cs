// See https://aka.ms/new-console-template for more information

// indlæse 2 informationer
// int, double, string, bool

Console.Write("Indtast navn : ");
string indlæstNavn = Console.ReadLine();

Console.Write("Indtast alder : ");
string alderStr = Console.ReadLine();
int alder = int.Parse(alderStr);

// udskrive tekst
udskrivLinje();
udskrivNavn(indlæstNavn);
Console.WriteLine("Du er med i ungdomskoret " + erMedIUngdomskor(alder));
udskrivLinje();


// tre metoder
// returtype navnPåMetoden (parametre) -- evt. tom hvis ingen parametre

void udskrivLinje()
{
    Console.WriteLine("**********************************************");
}

void udskrivNavn(string navn)
{
    // version1
    //Console.Write("   Velkommen ");
    //Console.WriteLine(navn);

    // version2
    Console.WriteLine("   Velkommen " + navn);

    //version3 - den benytter vi ikke i starten
    //Console.WriteLine($"   Velkommen {navn}");
}

bool erMedIUngdomskor (int alder)
{
    return (18 <= alder) && (alder <= 25);
}