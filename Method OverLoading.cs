using System;


namespace Method_OverLoading
{
    internal class Program
    {
        static int Sum(int Num1, int Num2)
        {
            return Num1 + Num2;
        }

        static int Sum(int Num1, int Num2, int Num3)
        {
            return Num1 + Num2 + Num3;
        }

        static float Sum(float Num1, float Num2, float Num3)
        {
            return Num1 + Num2 + Num3;
        }

        static double Sum(double Num1, double Num2, double Num3)
        {
            return Num1 + Num2 + Num3;
        }

        static void Main(string[] args)
        {

            Console.WriteLine("Sum of Numbers1: " + Sum(10, 30));

            Console.WriteLine("Sum of Numbers2: " + Sum(10, 30, 40));

            Console.WriteLine("Sum of Numbers3: " + Sum(10.9F, 30.9F, 49.7F));

            Console.WriteLine("Sum of Numbers4: " + Sum(10.30D, 30.47D, 30.58D));


            Console.ReadKey();
        }
    }
}
