class Functioner
{
    public static void Main(string[] args)

    {

        Console.WriteLine("test");

        // function är en grupp med koder som man refererar tillbaka för att ej upprepa sig själv

        //namnkonvention camelcase
        int evaJohansson = 5;  //deklarerar en variabel

        //snakecase
        string carl_felix = "5";  //deklarerar en variabel

        int antalKallelse = 0;

        //Pascalcase
        void AlrikHe()  //definerar en metod
        {
            string test = "hejsan";
            test += "!!,";
            System.Console.WriteLine($" ---- {test} Jag heter Sara");
            

            // plussar på alla varor
            // calc alla priser
            // calc frakt  if sats om det är över xx kr
            // konkat i kr eller

        }

        AlrikHe();  // kör , kalla , anropa , invokera (call / invoke)
        AlrikHe();  // kör , kalla , anropa , invokera (call / invoke)


        //parameter i funktionen 
        void addition(int tal1 , int tal2)
        {
            //int tal1 = 0 , tal2 = 0; 
            System.Console.WriteLine(tal1 + tal2);

        }
        //argument 
        addition(1,2);
        addition(3,5);


        string greeting()
        {
            return " Tjenare" + " Hejdå";

        }
        string text = "";
        //text = greeting();
        //System.Console.WriteLine(text);
        System.Console.WriteLine(greeting());

        decimal subtraction( int tal1 , int tal2);
        {
            return tal1 - tal2;
        }

        subtraction(10,2);

    }

}

