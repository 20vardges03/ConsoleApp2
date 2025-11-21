using System;
using System.Text;
class Program
{
    public static string krknel(string togh, int qanak)
    {
        StringBuilder a = new StringBuilder();
        for(int i=0; i<qanak; i++)
        {
            a.Append(togh);
        }
        return a.ToString();
    }
    static void Main()
    {
        Console.WriteLine("togh");
        string t = Console.ReadLine();
        Console.WriteLine("qani angam");
        int n = int.Parse(Console.ReadLine());
        string pahiraystex = krknel(t, n);
        Console.WriteLine("ardyunq");
        Console.WriteLine(pahiraystex);
    }
}