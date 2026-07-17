using System.Text;

string[] values = { "12.3", "45", "ABC", "11", "DEF" };
double finalnum = 0;
var builder = new StringBuilder();

foreach(string i in values)
{
    if(double.TryParse(i, out double num))
    {
        finalnum += num;
    }
    else
    {
        builder.Append(i);
    }
}

Console.WriteLine($"Message: {builder}");
Console.WriteLine($"Total: {finalnum}");
