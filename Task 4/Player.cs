class Player
{
    public string name;
    public int level;
    public double health;

    public Player()
    {
        name = "Unknown";
        level = 1;
        health = 100;
    }

    public Player(string n, int l, double h)
    {
        name = n;
        level = l;
        health = h;
    }
}