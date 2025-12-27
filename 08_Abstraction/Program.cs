// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");


ClothingShop c1 = new ClothingShop();
FoodShop f1 = new FoodShop();

c1.Open();
f1.Open();
c1.ClosingShop();

abstract class Shop
{
    public abstract void Open();
    public void ClosingShop()
    {
        Console.WriteLine("Store Closed");
    }
}

class ClothingShop : Shop
{
    public override void Open()
    {
        Console.WriteLine("Clothing Shop Open ");
    }

    public void SellJens()
    {
        Console.WriteLine("Sell Jens 44 ");
    }
}


class FoodShop : Shop
{
    public override void Open()
    {    
        Console.WriteLine("Food Shop Open");
    
    }
}


abstract class Hospital
{
    public abstract void Open();
}

class DinitistClinic : Hospital
{
    public override void Open()
    {
        Console.WriteLine("DinitistClinic Is Open");
    }
}

class ClsLibrary
{
    public int Sum (int x , int y)
        {
        return x + y;
        }

    public void add (int id , string name)
    {
        Console.WriteLine("dg");
    }


    public void add(string Name, int id)
    {
        Console.WriteLine("dg");
    }
}

