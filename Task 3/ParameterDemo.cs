class ParameterDemo
{
    public void Increase(ref int x)
    {
        x = x + 10;
    }

    public void GetFullName(out string n)
    {
        n = "Spandan Shrestha";
    }

    public int SumAll(params int[] nums)
    {
        int s = 0;
        foreach (int i in nums)
        {
            s = s + i;
        }
        return s;
    }
}