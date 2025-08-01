using System;


namespace C__Named_Arguments
{
    internal class Program
    {

        static void MyMethod(string Child1, string Child2, string Child3)
        {
            Console.WriteLine("The Youngest Child is: " + Child3);

        }
        static void Main(string[] args)
        {

            MyMethod(Child3: "Omar", Child1: "Saqer", Child2: "Hamza"); // Omar

            Console.ReadKey();
        }
    }
}
