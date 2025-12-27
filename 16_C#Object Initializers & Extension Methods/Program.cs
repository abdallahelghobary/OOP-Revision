// See https://aka.ms/new-console-template for more information
using _16_C_Object_Initializers___Extension_Methods;

Console.WriteLine("Hello, World!");

// 16 - C# Object Initializers & Extension Methods


Rectangle rec1 = new Rectangle()
{
    Width =14,
    Hieght = 25
};

rec1.Width = 10;
rec1.Hieght = 20;
Console.WriteLine("Assign Value: "+rec1.Width);
Console.WriteLine("Assign Value: "+rec1.Hieght);

Student student1 = new Student()
{
    Id = 1,
    Name = "Test1",
};

Student student2 = new()
{
    Id = 2,
    Name = "Test2"
};

Console.WriteLine("Extension : "+rec1.CalculatePermtier());

string s1 = "Hello";

string result =  s1.ToFirstUpper();
Console.WriteLine($"Result Extension Method: {s1.ToFirstUpper()}");

string Name = "ali";

Console.WriteLine(Name.ToFirstUpper());
public class Rectangle
{
    public int Width { get; set; }

    public int Hieght { get; set; }

    public Rectangle()
    {
        
    }
    public Rectangle(int width , int hieght)
    {
        Width = width;
        Hieght = hieght;
    }

    public int CalculateArea() => Width * Hieght;

   // public int CalculatePerimter => 2 * (Width * Hieght);


}

class Student
{
    public int Id { get; set; }

    public string Name { get; set; }

}