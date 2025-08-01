using System;


namespace Try_Catch
{
    internal class Program
    {
        static void Main(string[] args)
        {

            try
            {
                int[] MyNumbers = { 1, 2, 3 };
                Console.WriteLine(MyNumbers[10]);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }


            Console.ReadKey();
        }
    }
}
