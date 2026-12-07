class Bookstore
{
    public static void Main(string[] args)

    {

        Console.Write(" Welcome to the bookstore of the golden dragon \n Plese search for your requested title");

        string[] booktitleFantasy = { "Dragons of fire" , "Dragons of Life" , "Dragons in the passed" };

        Console.WriteLine(" Search for a booktitle in Category Fantasy: ");
        string search = Console.ReadLine() ?? "";

        bool found = false;

        foreach (string booktitleIArray in booktitleFantasy)
        {
            if (booktitleIArray.Contains(search, StringComparison.OrdinalIgnoreCase))
            {

                Console.WriteLine("Found: " + booktitleIArray);
                found = true;
            }
        }
        if (!found)
        {
            Console.WriteLine("No title found");
        }

        MyCategories();
        








    }

static void MyCategories()
    {
        string[] booktitleCondition = {"Cold" , "Warm" , "Dry" };

        Console.WriteLine(" Search for a booktitle in Category Condition: ");
        string search = Console.ReadLine() ?? "";

        bool found = false;

        foreach (string booktitleIArray in booktitleCondition)
        {
            if (booktitleIArray.Contains(search, StringComparison.OrdinalIgnoreCase))
            {

                Console.WriteLine("Found: " + booktitleIArray);
                found = true;
            }
        }
        if (!found)
        {
            Console.WriteLine("No title found");
        }

    }

}