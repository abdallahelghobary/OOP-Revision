namespace _01_Class_Object
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");

            Car car01 = new Car();

            car01.CarModel = "Totota";
            car01.Start();
            car01.Walk("Nano Nap");
        }

    }


    public class Car
    {
        public string CarModel;
        public string Color;

        public double CarPrice;
        public string Name;
        public int CarYear;

        public void Start()
        {
            Console.WriteLine("→→↑*↑↑*♫");
        }

        public string Walk(string nab) => nab;
        //{
        //return nab;  
        //}

        private int m_year;

        public int Year
        {
            get
            {
                if (m_year == 0)
                {
                    return m_year;
                }
                return m_year;
            }

            set
            {
                if (m_year == 10)
                {
                    m_year = value;
                }
            }
        }
    }
}
