using System.Globalization;
using System.Security.Cryptography;

class Villkor
{


    public static void Main(String[] args)
    {


        Console.Clear();  //rensar consolen

        //villkor  conditions

        System.Console.WriteLine(1 + 1 == 2);   // jämför båda sidorna om ==
        string namn = "kung";
        System.Console.WriteLine("kung" == namn);

        int age2 = 18;
        System.Console.WriteLine(age2 > 17);
        System.Console.WriteLine(17 < age2);

        System.Console.WriteLine(18 >= 18);  //större eller likamed

        bool svar2 = 18 >= 18;
        System.Console.WriteLine(svar2 + "boolvariabel");

        System.Console.WriteLine((18 <= 18) + "bool mindre än likamed");

        System.Console.WriteLine(1 != 1);  // inte likamed



        // if satser  if statements

        int age3 = 12;


        if (age3 >= 18)
        {
            System.Console.WriteLine("Yes Box");
            System.Console.WriteLine("Yes Box!!!");
        }
        else
        {
            System.Console.WriteLine("No box du är för liten");
            System.Console.WriteLine("No box!!");

        }

        // ReadLine



        System.Console.WriteLine("Skriv din ålder");
        //avbryta proigrammet med ctrl + c  cancel

        string svar;  //variabel
        svar = Console.ReadLine() ?? "";   // pausar och väntar på input
        Console.WriteLine("hejsan");

        System.Console.WriteLine(" Du skrev:" + svar);

        int age;
        age = int.Parse(svar);
        System.Console.WriteLine(age);

        if (age >= 18)
        {
            Console.WriteLine("Ja du är godkänd");
        }
        else
        {
            Console.WriteLine("Du är för liten");
        }
        /*         Console.WriteLine("Vad är 5 x 5? ");
                int tal = int.Parse(Console.ReadLine());

                if (tal == 5 * 5)
                {
                    System.Console.WriteLine(" Rätt svar! ");
                }
                else
                {
                    System.Console.WriteLine(" Fel svar!");
                } */


        System.Console.WriteLine("Vilken titel har du? drottning/prinsessa eller adel");
        string titel = Console.ReadLine().ToLower(); //till små bokstäver 

        if (titel == "drottning")  //nästing
            System.Console.WriteLine(" du är rikets härskarinna ");
        else if (titel == "prinsessa")
            System.Console.WriteLine(" du är rikets princessa ");
        else if (titel == "adel")  //nästing
            Console.WriteLine(" Du är adel ");
        else
            Console.WriteLine(" Du är pleb");


        switch (titel)
        {
            case "drottning":
                System.Console.WriteLine(" du är rikets härskarinna ");
                break;
            case "prinsessa":
                System.Console.WriteLine(" du är rikets princessa ");
                break;
            case "adel":
                Console.WriteLine(" Du är adel ");
                break;
            case
             Console.WriteLine(" Du är pleb");
                break;

        }





    }






}
