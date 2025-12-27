// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");


var list = new List<string>();

list.Add("Abdallah");
list.Append("Ahmed");
Console.WriteLine("Capacity: "+list.Capacity);

Cat cat1 = new Cat();

cat1.Eat();

Dog dog = new Dog();
dog.Eat();

public class Animal
{
    public string Name { get; set; }
    public double Weight { get; set; }

    //public Animal(string name , double weight)
    //{
    //     this.Name = name;
    //   this.Weight = weight;
    //}


    public virtual void Eat()
    {
        Console.WriteLine("Is Eating....");
    }              
}

public class Dog : Animal
{
   public override void Eat()
    {
        Console.WriteLine("Dog Is Eating");
    }
}

public class Cat : Animal
{
    //public Cat(string Name, double Weight)

    //    : base(Name, Weight.ToString()) { } 
 

}

 sealed class Garden
{
    int Id;
    double Erea;
}

class Garden2 //: Garden
{
    
}


