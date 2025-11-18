class Program
{
    static void Main()
    {
        Console.Write("Marks: ");
        int marks = int.Parse(Console.ReadLine());

        Console.Write("Total: ");
        int total = int.Parse(Console.ReadLine());

        double percent = (double)marks / total * 100;
        Console.WriteLine("Percentage = " + percent);
    }
}