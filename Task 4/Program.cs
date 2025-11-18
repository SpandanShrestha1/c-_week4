class Program
{
    static void Main()
    {
        Player p1 = new Player();
        Console.WriteLine(p1.name + " " + p1.level + " " + p1.health);

        Player p2 = new Player("Rohit", 5, 80.5);
        Console.WriteLine(p2.name + " " + p2.level + " " + p2.health);
    }
}