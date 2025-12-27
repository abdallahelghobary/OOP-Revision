// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

class Department
{
    public string Name { get; set; }
}
class Company
{
    public string Name { get; set; }

    public Department Department { get; set; }

  //  Aggregation[ Has a   ] 
}
class Employee
{
    public string Name { get; set; }

    public Department Department { get; set; }

    // Assosiation [ Uses A ]  
}

// Composition 

class Engine
{
    public string Model { get; set; }
}

class Car
{
    public string Name { get; set; }

    public Engine Engine { get; set; }

}


class Companys
{
    public string Name { get; set; }

    public Engine Engine { get; set; }

    public Car Car { get; set; }
    public Employee Employee { get; set; }

}

class Departments : Engine 
{
    public string Name { get; set; }

    public Department Department { get; set; }

}


interface IEmployees
{
    public string Name { get; set; }

    public void CalculateRatio();

}


struct SDepartments : IEmployees
{
    public int Total { get; set; }
    public string Name { get; set; }

    public void CalculateRatio()
    {
        Console.WriteLine();
    }

}