// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

Person person1 = new Person(10, "Ahmed");
person1.Id = 1;
person1.Name = "Lets Speaking Something Else";

ClsPerson clsPerson1 = ClsPerson.Find(10);

if (clsPerson1.Id != null)
{
    Console.WriteLine("Id:={0}", clsPerson1.Id);
    Console.WriteLine("Name:={0}", clsPerson1.Name);
    Console.WriteLine("Age:={0}", clsPerson1.Age);
}
else
    Console.WriteLine("Could Not Find the ID Given");

Console.WriteLine("~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~~");
ClsPerson clsPerson2 = ClsPerson.Find("Abdallah","p1234");

Console.WriteLine("Id:={0}", clsPerson1.Id);
Console.WriteLine("Name:={0}", clsPerson1.Name);
Console.WriteLine("Age:={0}", clsPerson1.Age);


public class Person
{
    private string name;
    private int id;

    public int Id
    {
        get => id;
        set
        {
            if (value == 1)
            {
                Console.WriteLine("An Error");
               // throw new Exception("Error");
            }
            id = value;
        }
    }

    public string Name
    {
        get => name;
        set => name = value;
    }

    public Person(int Id, string Name)
    {
        this.Id = Id;
        this.Name = Name;
    }
}

 class ClsPerson
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }

    public ClsPerson(int id, string name, short age)
    {
        this.Id = id;
        this.Name = name;
        this.Age = age;
    }

    public static ClsPerson Find(int ID)
    {
        if (ID == 10)
            return new ClsPerson(10, "Abdallah Ghobary", 19);
        else
            return null;
    }

    public static ClsPerson Find(string UserName, string Password)

    {
        if (UserName == "Abdallah" && Password == "p1234")
            return new ClsPerson(11, "Abdallah Ghobary", 19);
        else
            return null;
    }
}
