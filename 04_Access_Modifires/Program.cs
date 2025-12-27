namespace _04_Access_Modifires
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Car car1= new Car("White","Kia",2013);

            car1.CarDatail();


            Student student1, student2, student3;
            student1 = new Student();

            student2 = new Student("Ahmed",20);

            student3 = new Student("Anas", 15, "CCE", "3.5");

            student1.ShowData();
            student2.ShowData();
            student3.ShowData();

        }

        public class Student
        {
            public string Name;
            public int Age;
            public string Department;
            public string Grade;

            public Student()
            {
                
            }

            public Student(string Name, int age) : this("cto") 
            {
                this.Name = Name;
                this.Age = age;
            }
            public Student(string Name,int age,string Department,string Grade)
            {
                this.Name=Name;
                this.Age = age;
                this.Department = Department;
                this.Grade = Grade;
            }

            public void ShowData()
            {
                Console.WriteLine($"Name {Name} : Age {Age} : Department {Department} : Grade {Grade} ");
            }
        }


        public class Car
        {
            public string Model;
            public string Color;
            public int Year;

            public Car(string color,string model,int year)
            {
                this.Model = model;
                this.Color = color;
                this.Year = year;
            }

            public void CarDatail()
            {
                Console.WriteLine($"Model is {Model}");
                Console.WriteLine($"color is {Color}");
                Console.WriteLine($"Year is {Year}");

            }

        }

        
    }
}
