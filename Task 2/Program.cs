class Program
{
    static void Main()
    {
        Calculator c = new Calculator();
        c.PrintWelcome();

        Console.WriteLine(c.Add(3, 5));
        Console.WriteLine(c.Multiply(4));
        Console.WriteLine(c.Multiply(4, 2));
    }
}