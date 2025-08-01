using System;


namespace C__Return_Value
{
    internal class Program
    {

        static string GetMyName()
        {
            return "Ahmed Samman!";
        }

        static byte GetAge()
        {
            return 35;
        }

        static void Main(string[] args)
        {

            Console.WriteLine("My Name is: {0}", GetMyName());
            Console.WriteLine("My Age is: {0} years old.", GetAge());


            Console.ReadKey();
        }

    }
}
