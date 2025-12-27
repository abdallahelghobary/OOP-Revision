using System.IO;

// File I/O
Console.WriteLine("Hello, World!");


//StreamReader Str = new StreamReader(@"C:\Users\abdua\Desktop\CatReloded.txt");

//string line = Str.ReadLine();
//string line2 = Str.ReadLine();

//Console.WriteLine(line);
//string line;
//while ((line = Str.ReadLine()) != null)
//{
//    Console.WriteLine(line);
//}

// Read Fils
/*
string [] Result = File.ReadAllLines(@"C:\Users\abdua\Desktop\CatReloded.txt");

////for (int i = 0; i < Result.Length; i++)
//{
//    Console.WriteLine(Result[i]);
//}
foreach (var line in Result)
{
    Console.WriteLine(line);
}
*/


// Write Files

string FilePath = @"C:\Users\abdua\Desktop\newfileRW.txt";

StreamWriter writer = new StreamWriter(FilePath,append : true);

writer.WriteLine("===================================");
writer.WriteLine("Abdallah Elghobary");
writer.WriteLine("===================================");

writer.Close();
StreamReader Str = new StreamReader(@"C:\Users\abdua\Desktop\newfileRW.txt");

string line;
while ( (line = Str.ReadLine()) != null)
{
    Console.WriteLine(line);
}

