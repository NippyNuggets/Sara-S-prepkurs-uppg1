using System.Data.SqlTypes;
using System.Formats.Asn1;

class Character
{

    public static void Main(string[] args)
    {

        string name;
        Console.WriteLine(" Vad ska din karaktär heta?");
        name = Console.ReadLine() ?? "";

        string klass;
        Console.WriteLine(" Vilken klass vill du spela?");
        klass = Console.ReadLine() ?? "";

        string vapen;
        Console.WriteLine(" Vilket vapen vill du ha?");
        vapen = Console.ReadLine() ?? "";

        int health;
        Console.WriteLine(" Hur många häslopotions vill du köpa?");
        health = int.Parse(Console.ReadLine() ?? "");

        while (health > 5)      //förstår tanken med if else men gillar while bättre när jag såg den
        {
            Console.WriteLine(" Fel värde försök igen?");
            Console.WriteLine(" Hur många hälsopotions vill du köpa");
            health = int.Parse(Console.ReadLine() ?? "");
        }

        int guld = 50 - (health * 10);
        Console.WriteLine("Guld kvar att köpa för :" + guld);  //optional

        
        string fet = "\u001b[1m";           //optional bara för att testa 
        string normal = "\u001b[0m";

        Console.WriteLine(fet + "=== Karaktärskort ===" + normal);
        Console.WriteLine("Valt namn : " + name);
        Console.WriteLine("Vald Klass : " + klass);
        Console.WriteLine("Ditt vapen : " + vapen);
        Console.WriteLine("Antal hälsodrycker : " + health);
        Console.WriteLine("Ditt guld kvar : " + guld);

    }


}


