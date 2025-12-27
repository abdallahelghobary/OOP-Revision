// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// Struct 


Point point1 = new Point(10,5);
Point point2;
Console.WriteLine("P1: "+ point1.X);
point2 = point1;
Console.WriteLine("P2: "+point2.X);
point1.X = 30;

Console.WriteLine("P2:: " + point2.X);


interface IParentPoint
{
    int x { get; }
}
struct Point : IParentPoint
{
    public int X;
    public int Y;

    public Point(int y , int x)
    {
        X = x;
        Y = y;
    }

    public int x => throw new NotImplementedException();
}
