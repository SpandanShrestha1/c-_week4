enum DayType { Weekday, Weekend }

record Book(string title, string author, double price);

class Program
{
    static void Main()
    {
        Console.Write("Enter day: ");
        string d = Console.ReadLine().ToLower();

        if (d == "friday" || d == "saturday")
            Console.WriteLine(DayType.Weekend);
        else
            Console.WriteLine(DayType.Weekday);

        Book b1 = new Book("Clean Code", "Uncle Bob", 500);
        Book b2 = b1 with { price = 600 };
 Console.WriteLine(b1);
        Console.WriteLine(b2);
    }
}