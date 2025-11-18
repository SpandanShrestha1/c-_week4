class Program
{
    static void Main()
    {
        Student s1 = new Student();
        s1.name = "Asha";
        s1.age = 20;
        s1.major = "IT";

        Student s2 = new Student();
        s2.name = "Bikash";
        s2.age = 21;
        s2.major = "CS";

        Console.WriteLine(s1.name + " " + s1.age + " " + s1.major);
        Console.WriteLine(s2.name + " " + s2.age + " " + s2.major);
        Console.WriteLine("College: " + Student.college);
    }
}