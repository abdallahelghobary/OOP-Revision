// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

// Enum 

Console.WriteLine(WeekDays.Friday);
var Day =(int) WeekDays.Friday;
Console.WriteLine(Day);
// Revesion For Casting 

int fri = 5;
var aDay = (WeekDays)fri;
Console.WriteLine(aDay);


//
Console.Write("Enter Number:");
string input= Console.ReadLine();
int iInput = Convert.ToInt32(input);
var inputenum = (TraficLights)iInput;

switch (inputenum)
{
    case TraficLights.Green:
        Console.WriteLine("Go");
        break;

    case TraficLights.yellow:
        Console.WriteLine("Prepare");
        break;


    case TraficLights.Red:
        Console.WriteLine("Stop");
        break;

    default:
        Console.WriteLine("Invalid Number");
        break;
}

enum WeekDays { 
    Saturday=1 , Sunday , Monday ,
    Tuesday , Wensday , Thurasday ,
    Friday
};

enum TraficLights
{
    Green =1,
    yellow ,
    Red
}



