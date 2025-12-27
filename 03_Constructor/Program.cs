// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");



House house1 = new House();

house1.Color = "Read&Black";
house1.NumberRomes = 3;

Console.WriteLine($"Constructor :: {house1.Price}");
Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~`");
House house2 = new House();
Console.WriteLine($"Constructor :: {house2.Price}");

House house3 = new House(1000);

House house4 = new House();

Console.WriteLine($"House4 {house4.Color}");



//Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~`");

public class House
{
    public int Price;
    public int NumberRomes;
    public string Color;

    // Dafault Constructor
    public House() : this("Red")
    {
        Console.WriteLine("hOME cOLOR IS rED");
        NumberRomes = 3;

    }
    // Paramterized Constructor;

    public House(int price)
    {
        Price = price;
    }

    public House(string color /*, int numberofRooms*/)
    {
        Color = color;
       
    }
}
