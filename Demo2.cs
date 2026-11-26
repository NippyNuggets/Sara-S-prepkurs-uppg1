

using System.Security.Cryptography;
using Microsoft.VisualBasic;

class  Demo2
{
    

    public static void Main(String[] args)
    {
        
        System.Console.WriteLine("hello");

        //datatyper
        byte b = 255;
        short s = 3454;
        int  i = 200;
        long  l = 20000000;
        
        float f = 0.4f;
        double d = 0.233;  //default  utan bokstav
        decimal m = 0.345812348m;

        char c = '/';
        string str = "hello";
 

        System.Console.WriteLine(c);
        System.Console.WriteLine(str);
        int age = 50;
        System.Console.WriteLine("Sara är: " +age);

        System.Console.WriteLine($"Sara är: {age} år");

        string text1 = "han sa \"Hello\"!    \n dadada \t pada";
        string text2 = """ han sa "Hello"!""";
        string text3 = @" första
        andra
        tredje
        han sa";
        string text4 = 
        @"
          ( ( ( ( ) ) ) )
           (( (( )) ))
             ((   ))
               (())
                II
               (())
             ((   ))
           (( (( )) ))
          ( ( ( ( ) ) ) )";


        System.Console.WriteLine(text1);
        System.Console.WriteLine(text2);
        System.Console.WriteLine(text3);
        System.Console.WriteLine(text4);

        int nummer;
        double decimaltal = 2.5;
        nummer = (int)decimaltal; 
        decimaltal = 5;
        System.Console.WriteLine(decimaltal);


        int tal = 10;
        string namn = "Sara";
        namn = "Felix";
        //convert int till string
        namn = tal + ""; 
        namn = tal.ToString();  //inbyggd metod för att konvertera till string
        System.Console.WriteLine(namn);


        //boolean till string

        bool cool = true;        // false eller true / ja eller nej

        System.Console.WriteLine(" Is Sara cool? " + cool);

        string text6 = "hejsan";
        text6 = cool.ToString(); 
        System.Console.WriteLine(text6);

        //String till int
        string randomText = " 8 ";
        int on; 
        on = int.Parse(randomText);    // lite överkurs
        System.Console.WriteLine(on);




     }


}


