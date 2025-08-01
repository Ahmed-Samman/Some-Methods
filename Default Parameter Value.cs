using System;

namespace Default_Parameter_Value
{
    internal class Program
    {
        static void PrintMyInfo(string Name, byte Age, string Address = "No Address")
        {

            Console.WriteLine($"Name is: {Name}, Age is: {Age}, Address is: {Address}");

        }
        static void Main(string[] args)
        {

            PrintMyInfo("Ahmed Samman", 35);

            PrintMyInfo("Ahmed Samman", 35, "Egypt-Suze");

            Console.ReadKey();      
        }
    }
}
