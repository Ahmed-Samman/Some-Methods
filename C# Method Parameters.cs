using System;


namespace C__Method_Parameters
{
    internal class Program
    {
        static void PrintMyInfo(string Name, byte Age)
        {
            Console.WriteLine("My Name is: {0}", Name);
            Console.WriteLine("My Age is: {0}", Age);

        }
        static void Main(string[] args)
        {

            PrintMyInfo("Ahmed Samman", 35);


            Console.ReadKey();
        }
    }
}
