using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;

class Object
{
    string color = "yellow";
    

    public static void Main(string[] args)
    {
       Object blomma = new Object();
       Console.WriteLine(blomma.color);


    }



}
class Gamers
{
    static void MyGame(string namn , int age)
    {
        System.Console.WriteLine(namn + age);


    }



}
class Barajag
{
    public string namn = "Sara";
    public int age = 50;
    

}