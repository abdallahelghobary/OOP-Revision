// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

IShape rec1 = new Rectangle();
IShape cir1 = new Circle();
rec1.CalculateArea();
cir1.CalculateArea();


public interface IExamble
{
    string ToString();

    public int Ah { get; set; }

}

public interface IShape
{
    double CalculateArea();
}

public interface IColor
{
    string GetColor();
    double CalculateArea();
}

public class Rectangle : IShape // IColor
{
    public double Length { get; set; }
    public double Width { get; set; }

    public double IShape.CalculateArea()
    {
        return Length * Width;
    }
    
    public string GetColor()
  {
    return "yellow";
  }
}

public class Circle : IShape

{
    public double Redius { get; set; }
    public double Length { get; set; }

    public double Width { get; set; }

    public double CalculateArea()
    {
        return (Length * Width) * Redius;
    }

}