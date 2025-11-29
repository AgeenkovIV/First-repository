using Calculator;
using System;

namespace labwork2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string a = GetData("input first num");
            string b = GetData("input second num");
            string c = GetData("input operacion");
            var r = new reshenie();
            int result = r.Action(a, b, c, out string msg);
            Console.WriteLine($"{msg}{result}");
        }
        static string GetData(string inputMessage)
        {
        Console.WriteLine(inputMessage);
           return Console.ReadLine();
        }
    }
}
