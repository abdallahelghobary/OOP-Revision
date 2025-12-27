// See https://aka.ms/new-console-template for more information
using System.Reflection;
Console.WriteLine("Hello, World!");

/* Calculator calc1 = new Calculator();

Console.WriteLine(calc1.Name);

*/
Type typr = typeof(myclass);

Console.WriteLine($"Is Public : {typr.IsPublic}");
Console.WriteLine($"Is Not Public : {typr.IsNotPublic}");


Console.WriteLine(Calculator.Name);
Console.WriteLine( Math.Sqrt(25));

MJapani mJapani1 = new MJapani();
MJapani mJapani2 = new MJapani();
MJapani mJapani3 = new MJapani();
MJapani mJapani4 = new MJapani();

Console.WriteLine($"Number Of Japani {MJapani.NumberMJapani}");

// Instance For The First Time Only ; 
// Access Static Member (Field or Method )
Car.Drive();


//Console.WriteLine( "Car : "+Car.NumberofCall);
//Console.WriteLine( "Car : "+Car.NumberofCall);
//Car.Drive();


public class Car
{
    public static int NumberofCall = 0;
    public Car()
    {
        Console.WriteLine("Normal Constructor Called");
    }
     static Car()
    {
        Console.WriteLine("Static Constructor Called");

    }
    public static void Drive()
    {
        Console.WriteLine(Car.NumberofCall);
    }
}
class myclass
{

}
static class Calculator // Static is Class Cant Take Instance (object) Here .
{
    public static string Name = "Arithmatic";

    public static int AddNumber(int a , int b)
    {
        return a + b ;
    }
}



public class MJapani
{
    public static int NumberMJapani = 0;

    public MJapani()
    {
        NumberMJapani++;
    }

}



public  class Employee
{
    public string Name {  get; set; }

    public decimal BaseSalary { get; set; }
}

public static class SalaryCalculator
{
    public static decimal Calculate(Employee e) => e.BaseSalary;  //{ return e.BaseSalary; }
}

public static class EmployeeRepository
{
    public static void Save(Employee e) { /* الحفظ */ }
}

public static class ReportGenerator
{
    public static void Generate(Employee e) { /* طباعة التقرير */ }
}


