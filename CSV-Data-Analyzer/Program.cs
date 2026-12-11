Console.WriteLine("Hello, World!");

string[] lines = File.ReadAllLines("sales.csv");

foreach (string line in lines)
{
    Console.WriteLine(line);
}