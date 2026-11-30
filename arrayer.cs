class arrayer


{
    public static void Main()
    { /*
        //arrayer koncept 4
        //grupp med variabler med siffror för att hålla reda på vilket värde man pekar på

        //index
        string[] sarray = { "sara", "jenny" };
        int[] intArray = { 587, 22, 55 };


        //index
        string[] sarray2 = new string[2];
        int[] IntAarray2 = new int[2];
        sarray2[1] = "hello";
        IntAarray2[1] = 333;

        System.Console.WriteLine(sarray[0] + intArray[2]);
        System.Console.WriteLine(sarray2[1] + IntAarray2[1]);
        System.Console.WriteLine(123);

        Console.Clear();
        string[] blacklist = { "henrik", "eva", "mia", "mia" };
        System.Console.WriteLine($"i vår banlista för klubben så har vi{blacklist.Length} personer som ej får komma in");
        System.Console.WriteLine("sök igenom banlistan :");
        String name = Console.ReadLine();
        name = name.ToLower();
        System.Console.WriteLine(blacklist.Contains(name.ToLower()));
        System.Console.WriteLine(blacklist.IndexOf(name));
        System.Console.WriteLine(blacklist.GetValue(0) + blacklist[0]);  //båda funkar

        Array.Reverse(blacklist);   //reverse
        Array.Resize(ref blacklist, 5);   //ändrar längden så den har mer index än från början
        Array.Fill(blacklist, "Alrik");   //fyller blacklist med Alrik
        System.Console.WriteLine(blacklist.Length);
        blacklist[4] = "hejsan";
        // Array.Clear(blacklist);      //clear hela arrayen
        System.Console.WriteLine(blacklist[0] + " " + blacklist[1] + " " + blacklist[2] + " " + blacklist[3] + " " + blacklist[4]);
*/
        Console.Clear();


        //While
        if (true)
        {


        }

        int count = 10;
        while (count >= 0)
        {
            System.Console.WriteLine(count + ": while loop");
            // count = count + 1;
            count -= 1;

        }


        // do while  koncept 5


        int count2 = 0;
        do
        {
            System.Console.WriteLine(count2 + ": Do while loop");
            // count = count + 1;
            count2 += 1;
        }
        while (count2 < 10);




        // for

        int count3 = 10;
        while (count >= 0)
        {
            System.Console.WriteLine(count + ": while loop");
            // count = count + 1;
            count -= 1;
        }

        string[] blacklist = { "Patrik", "Lotta", "Fjodor", "Gunnar", "Drutten", "Simon" };
        for (int i = 0; i < blacklist.Length; i++)
        {
            System.Console.WriteLine("for loop " + i + " " + blacklist[i]);

        }


        int index = 0;

        foreach (string x in blacklist)
        {
            System.Console.WriteLine(" blacklist each" + index);
            index++;
            if (index == 5) break;
        }


        int c = 10;
        while (c >= 0)
        {
            c -=1;
            if (c == 5) continue;
            System.Console.WriteLine("continue loop:" + c);
        }


    }




}




