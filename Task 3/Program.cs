class Program
{
    static void Main()
    {
        ParameterDemo p = new ParameterDemo();

        int a = 5;
        p.Increase(ref a);
        Console.WriteLine(a);

        p.GetFullName(out string f);
        Console.WriteLine(f);

        Console.WriteLine(p.SumAll(1,2,3));
    }
}