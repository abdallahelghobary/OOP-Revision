// See https://aka.ms/new-console-template for more information
using AgEmp = Employee.AG.Employee;
using EmployeeLibrary;

Console.WriteLine("Hello, World!");

//  Namespaces & Assemblies

ClsEmployee emd = new();

emd.Print();
emd.Id = 5;
// Resolving Conflicts 

Employee.Hr.Employee employee = new ();
employee.Id = 5;

AgEmp employee1 = new(10,"Anas");

namespace Employee.Hr
{
    class Employee
    {
        public int Id { get; set; }
    }
}

namespace Employee.AG
{
    class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public Employee(int id , string name)
        {
            this.Id = id;   
            this.Name = name;
        }
    }
}

