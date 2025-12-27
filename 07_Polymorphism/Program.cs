// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");




// Particlar Examble 


List<Animal> animals = new List<Animal>()
{
    new Dog1 (),
    new Cat1 (),
    new Bird (),
    new Cow ()
};

foreach    (Animal animal in animals)
{
    animal.MakeSound ();
}





Console.WriteLine("======================");

Animal dog1 = new Dog1();
dog1.MakeSound();
Animal cat1 = new Cat1();
cat1.MakeSound();



// 


Calculator calc1 = new Calculator();

var Result = calc1.add(10, 10);
Console.WriteLine(Result);





// Dynamic Polymorphism ( Run Time Polymorphism )
public class Animal
{
    public virtual void MakeSound()
    {
        Console.WriteLine("Animal Make Sound ");
    }
}

class Dog1 : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Dog Barcs ");
    }
}

class Cat1 : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Cat Meaw ");
    }
}



// Static Polymorphism ( Method Overloding ) ( Compile Time ) 

class Calculator
{
    public int add (int a , int b)
    {
        return a + b;
    }

    public double add(double a, double b)
    {
        return a + b;
    }

    public double add(double a, double b,double c)
    {
        return a + b + c;
    }
}

// 

class Bird : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Bird Sound");
    }
}

class Cow : Animal
{
    public override void MakeSound()
    {
        Console.WriteLine("Cow Moos");
    }
}